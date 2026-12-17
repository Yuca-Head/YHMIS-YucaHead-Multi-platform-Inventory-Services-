using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;
using YHMIS.ThirdParty.Application.ThirdpartyRoles.Dtos;

namespace YHMIS.Thirdparty.Application.Mappers;

public static class RoleMappers
{
    public static RoleDto ToDto(this ThirdpartyRole entity)
    => new(entity.Key, entity.Code!, entity.IsActive);

    public static CustomerRoleDto ToDto(this CustomerRole entity)
    => new(entity.Key);

    public static SupplierRoleDto ToDto(this SupplierRole entity)
    => new(entity.Key);

    public static SupplierProductDto ToDto(this SupplierProduct entity)
    => new(entity.ProductId, entity.SupplierId, entity.Cost);

}