using OneOf;
using OneOf.Types;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using Error = YHMIS.Shared.Results.Error;

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;

public sealed class AssignRoleHandler(IThirdpartyRoleRepository repository, IThirdpartyRepository thirdpartyRepository)
{
    public Task<OneOf<Success, NotFound, Shared.Results.Error>> HandleForCustomer(AssignRoleCommand command)
    => Handle(command.ThirdpartyId, command.Code, repository.AssingAsACustomer);

    public Task<OneOf<Success, NotFound, Shared.Results.Error>> HandleForSupplier(AssignRoleCommand command)
    => Handle(command.ThirdpartyId, command.Code, repository.AssignAsASupplier);

    private async Task<OneOf<Success, NotFound, Shared.Results.Error>> Handle
    (int thirdPartyId, string code, Func<int, string, Task<Error?>> func)
    {   
        var exists = await thirdpartyRepository.Exists(thirdPartyId);

        if (!exists)
            return new NotFound();

        var result = await func(thirdPartyId, code);
        
        if(result.HasValue)
            return result ?? throw new Exception("The error was not supposed to be null");

        return new Success();
    }


}