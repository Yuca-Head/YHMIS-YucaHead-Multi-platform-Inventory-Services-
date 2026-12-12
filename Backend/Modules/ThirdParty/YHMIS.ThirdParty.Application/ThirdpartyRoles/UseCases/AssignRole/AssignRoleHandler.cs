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

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;

public sealed class AssignRoleHandler
(IThirdpartyRoleRepository repository, IThirdpartyRepository thirdpartyRepository, IUnitOfWork unitOfWork)
: Handler(unitOfWork)
{
    public async Task<OneOf<Success, NotFound, Error>> HandleForCustomer(AssignRoleCommand command)
    {
        var result = CreateRolFromCommand(command, CustomerRoleOperations.Create);

        if(result.HasError)
            return result.Error.Value;

        return await Handle(result.Value, repository.AssignAsACustomer);
    }
    public async Task<OneOf<Success, NotFound, Error>> HandleForSupplier(AssignRoleCommand command)
    {
        var result = CreateRolFromCommand(command, SupplierRoleOperations.Create);

        if(result.HasError)
            return result.Error.Value;

        return await Handle(result.Value, repository.AssignAsASupplier);
    }

    private async Task<OneOf<Success, NotFound, Error>> Handle<TEntity>
    (TEntity entity, Func<TEntity, Task> func) where TEntity : IEntity<int>
    {   
        var exists = await thirdpartyRepository.ExistsAsync(entity.Key);

        if (!exists)
            return new NotFound();

        await func(entity);

        await SaveChangesAsync();

        return new Success();
    }

    internal async Task<OneOf<Success<int>, NotFound, Error>> AssingRole(AssignRoleCommand command)
    {
        var exists = await thirdpartyRepository.ExistsAsync(command.ThirdpartyId);

        if (!exists)
            return new NotFound();

        var result = ThirdpartyRoleOperations.Create(command.ThirdpartyId, command.Code);
        if (result.HasError)
            return result.Error.Value;
        
        var roleId = await repository.AssignRole(result.Value);

        return new Success<int>(roleId);
    }
    
    private static Shared.Results.Result<T> CreateRolFromCommand<T>(AssignRoleCommand command, 
    Func<ThirdpartyRole, Shared.Results.Result<T>> operation)
    {
        var result = ThirdpartyRoleOperations.Create(command.ThirdpartyId, command.Code);

        if(result.HasError)
            return Shared.Results.Result<T>.Failure(result.Error.Value);
        
        return operation(result.Value);
    }



}