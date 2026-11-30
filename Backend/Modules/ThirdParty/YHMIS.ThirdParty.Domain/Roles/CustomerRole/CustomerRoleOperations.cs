using YHMIS.Shared.Results;

namespace YHMIS.Thirdparty.Domain.Roles.CustomerRole;


public static class CustomerRoleOperations
{
    public static Result<CustomerRole> Create(ThirdpartyRole role)
    {
        return Result<CustomerRole>.Success(new(role));
    }
}
