using System.Runtime.ExceptionServices;
using OneOf;
using OneOf.Types;
using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Application.Results;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

namespace YHMIS.Thirdparty.Application.Thirdparties.UseCases.Create;

public sealed class CreateHandler(IThirdpartyRepository repository, IThirdpartyRoleRepository roleRepository, IUnitOfWork unitOfWork)
: Handler(unitOfWork)
{
    public async Task<OneOf<Success<ThirdpartyDto>, AlreadyExists, Shared.Results.Error>> Handle(CreateCommand command)
    {

        if(!command.IsCustomer && !command.IsSupplier)
            return new Shared.Results.Error("Thirdparty.InvalidOperation.Roles", "Third-party was expected to have at least one role.");

        var operation = Thirdparty.Domain.Thirdparties.ThirdpartyOperations.Create(default, command.Name, command.RUC);

        if(operation.HasError)
            return operation.Error ?? throw new Exception("UNEXPECTED EXCEPTION; Error from result must be not null");
        
        if(await roleRepository.CodeExistsAsync(command.Code!))
            return new AlreadyExists();

        var id = await repository.AddAsync(operation.Value!);
        
        var roleResult = ThirdpartyRoleOperations.Create(id, command.Code);

        if(roleResult.HasError)
            return roleResult.Error!.Value;

        await SaveChangesAsync();

        var role = roleResult.Value;
        await roleRepository.AssignRole(role);

        await SaveChangesAsync();
        if (command.IsCustomer)
        {
            var r = CustomerRoleOperations.Create(role);
            
            if(r.HasError)
                return r.Error.Value;
            await roleRepository.AssignAsACustomer(r.Value);
        }
        if (command.IsSupplier)
        {
            var r = SupplierRoleOperations.Create(role);
            
            if(r.HasError)
                return r.Error.Value;
            await roleRepository.AssignAsASupplier(r.Value);
        }

        await SaveChangesAsync();
        var tp = await repository.GetLastAsync();
        return new Success<ThirdpartyDto>(tp.ToDto());
    }
}