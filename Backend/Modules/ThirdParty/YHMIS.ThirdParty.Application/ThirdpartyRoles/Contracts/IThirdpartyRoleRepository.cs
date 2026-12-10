using System.IO.Pipelines;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;

public interface IThirdpartyRoleRepository
{
    Task<Error?> AssingAsACustomer(int thirdPartyId, string? code);
    Task<Error?> AssignAsASupplier(int thirdPartyId, string? code);
}