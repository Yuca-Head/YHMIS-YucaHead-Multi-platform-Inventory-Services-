using System.IO.Compression;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Abstractions;
using Shared.Infrastructure.PostgreSQL.Persistence;
using Shared.Infrastructure.PostgreSQL.Util;
using YHMIS.Shared.Application.Models;
using YHMIS.Shared.Application.Results;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;

namespace YHMIS.Thirdparty.Infrastructure.Repositories;

public sealed class ThirdpartyRoleRepository : 
Repository<int, ThirdpartyRole, YhmisDbContext>, IThirdpartyRoleRepository
{

    public ThirdpartyRoleRepository(YhmisDbContext context)
    : base(new(context.Roles, context))
    {
        _supplierPaginator = new(Context.Suppliers, x => x.Key);
        _customerPaginator = new(Context.Customers, x => x.Key);
        _productsPaginator = new(Context.SupplierProducts, x => x.Key, 
        cursor => 
            sp =>
            sp.SupplierId == cursor.SupplierId &&
            sp.ProductId > cursor.ProductId
        ){SecondKeySelector = x => new(x.ProductId, 0)};
    }
    protected override YhmisDbContext Context {get => base.Context; init => base.Context = value;}

    private readonly Paginator<int, CustomerRole> _customerPaginator;
    private readonly Paginator<int, SupplierRole> _supplierPaginator;
    private readonly Paginator<SupplierProductCode, SupplierProduct> _productsPaginator;

    public async Task AssignAsASupplier(SupplierRole role)
    {
        Context.Roles.Attach(role.Role);
        Context.Suppliers.Add(role);
    }

    public async Task AssignAsACustomer(CustomerRole role)
    {
        Context.Roles.Attach(role.Role);
        Context.Customers.Add(role);
    }

    public Task<bool> ExistsAsync(int thirdPartyId)
    => Context.Roles.AnyAsync(x => x.Key == thirdPartyId);

    public async Task<int> AssignRole(ThirdpartyRole role)
    {
        Context.Roles.Attach(role); 
        Context.Roles.Add(role);

        return await NextId();
    }

    private async Task<int> NextId()
    => (await Context.Roles.Select(x => x.Key).Order().LastOrDefaultAsync()) + 1;

    public async Task<bool> HasCustomerRole(int thirdPartyId)
    => await Context.Customers.AnyAsync(x => x.Key == thirdPartyId);

    public async Task<bool> HasSupplierRole(int thirdPartyId)
    => await Context.Suppliers.AnyAsync(x => x.Key == thirdPartyId);

    public async Task<CustomerRole?> GetCustomerAsync(int thirdPartyId)
    => await Context.Customers.FirstOrDefaultAsync(x => x.Key == thirdPartyId);

    public async Task<SupplierRole?> GetSupplierAsync(int thirdPartyId)
    => await Context.Suppliers.FirstOrDefaultAsync(x => x.Key == thirdPartyId); 

    public Task<PagedResult<int, SupplierRole>> GetSupplierPage
    (int cursor, int pageSize, Expression<Func<SupplierRole, bool>>? predicate = null)
    => _supplierPaginator.GetPage(cursor, pageSize, predicate);

    public Task<PagedResult<int, SupplierRole>> GetSupplierPage(int pageSize, Expression<Func<SupplierRole, bool>>? predicate = null)
    => _supplierPaginator.GetPage(pageSize, predicate);

    public Task<PagedResult<int, CustomerRole>> GetCustomerPage
    (int cursor, int pageSize, Expression<Func<CustomerRole, bool>>? predicate = null)
    => _customerPaginator.GetPage(cursor, pageSize, predicate);

    public Task<PagedResult<int, CustomerRole>> GetCustomerPage(int pageSize, Expression<Func<CustomerRole, bool>>? predicate = null)
    => _customerPaginator.GetPage(pageSize, predicate);

    //Sensitive
    public Task<bool> CodeExistsAsync(string code)
    => Context.Roles.AnyAsync(x => x.Code == code);

    public async Task<IEnumerable<CustomerRole>> CustomerWhere(Expression<Func<CustomerRole, bool>> predicate)
    => Context.Customers.Where(predicate);

    public async Task<IEnumerable<SupplierRole>> SupplierWhere(Expression<Func<SupplierRole, bool>> predicate)
    => Context.Suppliers.Where(predicate);

    public async Task<PagedResult<SupplierProductCode, SupplierProduct>> GetSupplierProductsPage
    (int supplierId, PagedRequest<SupplierProductCode> pagedRequest, Expression<Func<SupplierProduct, bool>>? predicate = null)
    {
        var cursor = pagedRequest.Cursor;
        
        return await (cursor is null ?
        _productsPaginator.GetPage(pagedRequest.PageSize, predicate) :
        _productsPaginator.GetPage(cursor, pagedRequest.PageSize, predicate)
        );
    }

    public async Task<(bool SupplierFound, bool ProductFound)> AddProductToSupplier(SupplierProduct supplierProduct)
    {
        var existsRole = await HasSupplierRole(supplierProduct.SupplierId);
        var existsProduct = false/*await Context.Products.AnyAsync(x => x.Key == supplierProduct.ProductId)*/;

        if(!existsRole  || !existsProduct)
            return (existsRole, existsProduct);
        
        Context.SupplierProducts.Add(supplierProduct);
        return (existsRole, existsProduct);
    }

    public Task<bool> SupplierHasProduct(int supplierId, int productId)
    => Context.SupplierProducts.AnyAsync(x => x.SupplierId == supplierId && x.ProductId == productId);
}