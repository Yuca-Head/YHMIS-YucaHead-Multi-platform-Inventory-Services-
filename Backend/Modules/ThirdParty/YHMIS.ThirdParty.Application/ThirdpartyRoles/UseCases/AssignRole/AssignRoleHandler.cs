using OneOf;
using OneOf.Types;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using Error = YHMIS.Shared.Results.Error;
using YHMIS.Shared.Abstractions;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Application.Results;

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;

public sealed class AssignRoleHandler
(IThirdpartyRoleRepository repository, IUnitOfWork unitOfWork)
: Handler(unitOfWork)
{
    public async Task<OneOf<Success, NotFound, AlreadyExists, Error>> HandleForCustomer(AssignRoleCommand command)
    {

        var result = CreateRolFromCommand(command, CustomerRoleOperations.Create);

        if(result.HasError)
            return result.Error!.Value;
        return await Handle(result.Value, repository.AssignAsACustomer, repository.HasCustomerRole, result.Value.Role.Code);
    }
    public async Task<OneOf<Success, NotFound, AlreadyExists, Error>> HandleForSupplier(AssignRoleCommand command)
    {
        var result = CreateRolFromCommand(command, SupplierRoleOperations.Create);

        if(result.HasError)
            return result.Error!.Value;
        return await Handle(result.Value, repository.AssignAsASupplier!, repository.HasSupplierRole, result.Value.Role.Code);
    }

    private async Task<OneOf<Success, NotFound, AlreadyExists, Error>> Handle<TEntity>
    (TEntity entity, Func<TEntity, Task> save, Func<int, Task<bool>> checkIfExists, string? code) where TEntity : IEntity<int>
    {   
        var codeExists = code is not null && await repository.CodeExistsAsync(code);
        if(await checkIfExists(entity.Key) || codeExists)
            return new AlreadyExists();
        

        var exists = await repository.ExistsAsync(entity.Key);

        if (!exists)
            return new NotFound();

        await save(entity);

        await SaveChangesAsync();

        return new Success();
    }

    
    private static Shared.Results.Result<T> CreateRolFromCommand<T>(AssignRoleCommand command, 
    Func<ThirdpartyRole, Shared.Results.Result<T>> operation)
    {
        var result = ThirdpartyRoleOperations.Create(command.ThirdpartyId, command.Code);

        if(result.HasError)
            return Shared.Results.Result<T>.Failure(result.Error!.Value);
        

        return operation(result.Value);
    }



}