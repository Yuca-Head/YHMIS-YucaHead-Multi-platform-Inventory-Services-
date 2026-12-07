using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

namespace YHMIS.Thirdparty.Application.Mappers;

public static class RoleMappers
{
    public static RoleDto ToDto(this ThirdpartyRole entity)
    => new(entity.Id, entity.Key, entity.IsActive);

    public static CustomerRoleDto ToDto(this CustomerRole entity)
    => new(entity.Role.ToDto());

    public static SupplierRoleDto ToDto(this SupplierRole entity)
    => new(entity.Role.ToDto());
}