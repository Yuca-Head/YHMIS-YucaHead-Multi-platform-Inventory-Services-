using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

namespace YHMIS.Thirdparty.Application.Thirdparties.Dtos;

public sealed record ThirdpartyWithRoles(ThirdpartyDto Thirdparty, CustomerRoleDto? CustomerRole, SupplierRoleDto? SupplierRole);