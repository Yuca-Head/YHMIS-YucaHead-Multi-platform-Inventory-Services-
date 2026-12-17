using System.Linq.Expressions;
using OneOf;
using OneOf.Types;
using YHMIS.Shared.Application.Models;
using YHMIS.Shared.Application.Results;
using YHMIS.Shared.Application.Util;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;
using YHMIS.ThirdParty.Application.Results;
using YHMIS.ThirdParty.Application.ThirdpartyRoles.Dtos;

namespace YHMIS.ThirdParty.Application.ThirdpartyRoles.UseCases.Supplier.GetSupplierProductPage;

public sealed class GetSupplierProductPageHandler(IThirdpartyRoleRepository repository)
{
    public async Task<OneOf<Success<PagedResult<SupplierProductCode, SupplierProductDto>>, NotFound>> Handle
    (int supplierId, PagedRequest<SupplierProductCode> request, Func<SupplierProductDto, bool>? predicate = null)
    {
        var exists = await repository.HasSupplierRole(supplierId);

        if(!exists)
            return new NotFound();
        
        var productPage = await repository.GetSupplierProductsPage(supplierId, request, null);

        var dtoPage = productPage.Map(x => x.ToDto(), predicate); 

        return new Success<PagedResult<SupplierProductCode, SupplierProductDto>>(dtoPage);
    }
}