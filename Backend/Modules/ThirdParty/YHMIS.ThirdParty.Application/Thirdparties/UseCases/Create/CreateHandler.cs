using OneOf;
using OneOf.Types;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;

namespace YHMIS.Thirdparty.Application.Thirdparties.UseCases.Create;

public sealed class CreateHandler(IThirdpartyRepository repository, AssignRoleHandler assignRoleHandler)
{
    public async Task<OneOf<Success<ThirdpartyDto>, Shared.Results.Error>> Handle(CreateCommand command)
    {
        var thirdpartyResult = await repository.Create(command.Name, command.RUC);
        
        if(thirdpartyResult.HasError)
            return thirdpartyResult.Error ?? throw new Exception("UNEXPECTED EXCEPTION; Error from result must be not null");

        if(command.IsCustomer)
        {
            var r = await assignRoleHandler.HandleForCustomer(thirdpartyResult.Value!.Key);

            if (r.IsT2)
                return r.AsT2;
        }
        if(command.IsSupplier)
        {
            var r = await assignRoleHandler.HandleForSupplier(thirdpartyResult.Value!.Key);

            if (r.IsT2)
                return r.AsT2;
        }

        return new Success<ThirdpartyDto>(thirdpartyResult.Value!.ToDto());
    }
}