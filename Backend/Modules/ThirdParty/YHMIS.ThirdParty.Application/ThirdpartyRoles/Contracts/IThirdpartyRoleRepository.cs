using System.IO.Pipelines;
using System.Linq.Expressions;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Application.Models;
using YHMIS.Shared.Application.Results;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;

public interface IThirdpartyRoleRepository : IRepository<int, ThirdpartyRole>
{
    Task AssignAsACustomer(CustomerRole role);
    Task AssignAsASupplier(SupplierRole role);
    Task<int> AssignRole(ThirdpartyRole role);
    Task<bool> ExistsAsync(int thirdPartyId);
    Task<bool> HasCustomerRole(int thirdPartyId);
    Task<bool> HasSupplierRole(int thirdPartyId);
    Task<bool> CodeExistsAsync(string code);

    Task<CustomerRole?> GetCustomerAsync(int thirdPartyId);
    Task<SupplierRole?> GetSupplierAsync(int thirdPartyId);
    
    Task<IEnumerable<CustomerRole>> CustomerWhere(Expression<Func<CustomerRole, bool>> predicate);
    Task<IEnumerable<SupplierRole>> SupplierWhere(Expression<Func<SupplierRole, bool>> predicate);


#region supplier


    Task<PagedResult<SupplierProductCode, SupplierProduct>> GetSupplierProductsPage
    (int supplierId, PagedRequest<SupplierProductCode> pagedRequest, Expression<Func<SupplierProduct, bool>>? predicate = null);






    /// <summary>
    /// Adds a product to a supplier.
    /// </summary>
    ///<returns>
    /// Values found, if one of them is false, it means that operation couldn't be completed.
    /// Otherwise, product now belongs to supplier just if supplier does not already have it.
    ///</returns>
    Task<(bool SupplierFound, bool ProductFound)> AddProductToSupplier(SupplierProduct supplierProduct);

    Task<bool> SupplierHasProduct(int supplierId, int productId);
#endregion
}   