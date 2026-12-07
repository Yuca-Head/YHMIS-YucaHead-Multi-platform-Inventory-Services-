using OneOf;
using OneOf.Types;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;

public sealed class AssignRoleHandler(IThirdpartyRoleRepository repository)
{
    public Task<OneOf<Success<Empty>, NotFound, Shared.Results.Error>> HandleForCustomer(int thirdPartyId)
    => Handle(thirdPartyId, repository.AssingAsACustomer);

    public Task<OneOf<Success<Empty>, NotFound, Shared.Results.Error>> HandleForSupplier(int thirdPartyId)
    => Handle(thirdPartyId, repository.AssignAsASupplier);

    private static async Task<OneOf<Success<Empty>, NotFound, Shared.Results.Error>> Handle
    (int thirdPartyId, Func<int, Task<Shared.Results.Result<Empty>?>> func)
    {
        var result = await func(thirdPartyId);

        if (result is null)
            return new NotFound();
        
        if(result.HasError)
            return result.Error ?? throw new Exception("The error was not supposed to be null");

        return new Success<Empty>(result.Value);
    }


}