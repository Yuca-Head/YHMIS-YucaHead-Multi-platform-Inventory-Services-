using OneOf;
using OneOf.Types;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;

namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.Get;

public sealed class GetHandler(IThirdpartyRoleRepository repository)
{
    public async Task<OneOf<Success<CustomerRoleDto>, NotFound>> GetCustomer(int id)
    {
        var role = await repository.GetCustomerAsync(id);

        if(role is null)
            return new NotFound();

        return new Success<CustomerRoleDto>(role.ToDto());
    }

    public async Task<OneOf<Success<SupplierRoleDto>, NotFound>> GetSupplier(int id)
    {
        var role = await repository.GetSupplierAsync(id);

        if(role is null)
            return new NotFound();

        return new Success<SupplierRoleDto>(role.ToDto());
    }
}