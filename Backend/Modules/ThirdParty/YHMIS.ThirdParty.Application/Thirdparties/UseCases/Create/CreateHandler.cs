using System.Runtime.ExceptionServices;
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
        if(!command.IsCustomer && !command.IsSupplier)
            return new Shared.Results.Error("Thirdparty.InvalidOperation.Roles", "Third-party was expected to have at least one role.");

        var operation = Thirdparty.Domain.Thirdparties.ThirdpartyOperations.Create(default, command.Name, command.RUC);

        if(operation.HasError)
            return operation.Error ?? throw new Exception("UNEXPECTED EXCEPTION; Error from result must be not null");

        var thirdpartyResult = await repository.AddAsync(operation.Value!);
        

        if(command.IsCustomer)
        {
            var r = await assignRoleHandler.HandleForCustomer(new(thirdpartyResult!.Key, command.Code!));

            if (r.IsT2)
                return r.AsT2;
            if(r.IsT1)
                throw new ArgumentException(nameof(r));
        }
        if(command.IsSupplier)
        {
            var r = await assignRoleHandler.HandleForSupplier(new(thirdpartyResult!.Key, command.Code!));

            if (r.IsT2)
                return r.AsT2;
            if(r.IsT1)
                throw new ArgumentException(nameof(r));
        }

        return new Success<ThirdpartyDto>(thirdpartyResult.ToDto());
    }
}