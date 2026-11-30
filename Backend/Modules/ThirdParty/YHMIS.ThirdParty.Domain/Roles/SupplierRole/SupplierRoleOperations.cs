using YHMIS.Shared.Results;

namespace YHMIS.Thirdparty.Domain.Roles.SupplierRole;


public static class SupplierRoleOperations
{
    public static Result<SupplierRole> Create(ThirdpartyRole role)
    {
        return Result<SupplierRole>.Success(new(role));
    }


}
