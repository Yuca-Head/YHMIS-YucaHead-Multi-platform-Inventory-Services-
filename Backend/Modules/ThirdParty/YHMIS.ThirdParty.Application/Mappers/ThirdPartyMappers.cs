using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

namespace YHMIS.Thirdparty.Application.Mappers;


public static class ThirdpartyMappers
{
    public static ThirdpartyDto ToDto(this Domain.Thirdparties.Thirdparty entity)
    => new(entity.Key, entity.Name, entity.RUC);

    public static ThirdpartyWithRoles WithRoles(this Domain.Thirdparties.Thirdparty entity,
    CustomerRole? customerRole, SupplierRole? supplierRole)
    => new(entity.ToDto(), customerRole?.ToDto(), supplierRole?.ToDto());
}