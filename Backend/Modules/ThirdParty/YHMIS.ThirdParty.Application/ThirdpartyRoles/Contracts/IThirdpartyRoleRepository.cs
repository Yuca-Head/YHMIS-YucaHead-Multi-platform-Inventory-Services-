using System.IO.Pipelines;
using System.Linq.Expressions;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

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


}