using System.IO.Pipelines;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;

public interface IThirdpartyRoleRepository
{
    Task AssignAsACustomer(CustomerRole role);
    Task AssignAsASupplier(SupplierRole role);
    Task<int> AssignRole(ThirdpartyRole role);
    Task<bool> ExistsAsync(int thirdPartyId);
    Task<bool> HasCustomerRole(int thirdPartyId);
    Task<bool> HasSupplierRole(int thirdPartyId);

    Task<CustomerRole?> GetCustomerAsync(int thirdPartyId);
    Task<SupplierRole?> GetSupplierAsync(int thirdPartyId);
    Task<ThirdpartyRole?> GetAsync(int thirdPartyId);
}