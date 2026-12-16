using OneOf;
using OneOf.Types;
using YHMIS.Shared.Application.Models;
using YHMIS.Shared.Application.Results;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Dtos;



namespace YHMIS.Thirdparty.Application.Thirdparties.UseCases.GetWithRoles;
public sealed class GetWithRolesHandler(IThirdpartyRepository repository, IThirdpartyRoleRepository roleRepository)
{
    public async Task<OneOf<Success<ThirdpartyWithRoles>, NotFound>> Hadle(int id)
    {
        var tp = await repository.GetAsync(id);

        if(tp is null)
            return new NotFound();

        var supplier = await roleRepository.GetSupplierAsync(id);
        var customer = await roleRepository.GetCustomerAsync(id);

        SupplierRoleDto? supplierDto = null;
        CustomerRoleDto? customerDto = null;
        if(supplier is not null)
            supplierDto = supplier.ToDto();
        
        if(customer is not null)
            customerDto = customer.ToDto();
        
        return new Success<ThirdpartyWithRoles>(new (tp.ToDto(), customerDto, supplierDto));
    }
    public async Task<PagedResult<int, ThirdpartyWithRoles>> GetPage(PagedRequest<int?, ThirdpartyWithRoles> request)
    {
        var pagedRoles = await (request.Cursor is null ?  repository.GetPage(request.PageSize) : 
        repository.GetPage(request.Cursor.Value, request.PageSize, null));

        var dtos = await repository.GetWithRolesAsync(pagedRoles.Items.Select(x => x.Key));
        
        return new([.. dtos], pagedRoles.NextCursor, pagedRoles.PageSize, pagedRoles.HasMore);
    }
}