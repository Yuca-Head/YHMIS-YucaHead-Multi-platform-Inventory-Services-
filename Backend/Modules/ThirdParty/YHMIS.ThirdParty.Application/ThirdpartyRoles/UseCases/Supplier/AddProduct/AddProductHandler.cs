using OneOf;
using OneOf.Types;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;
using YHMIS.ThirdParty.Application.Results;
using YHMIS.ThirdParty.Application.ThirdpartyRoles.Dtos;

namespace YHMIS.ThirdParty.Application.ThirdpartyRoles.UseCases.Supplier.AddProduct;

public sealed class AddProductHandler(IUnitOfWork unitOfWork, IThirdpartyRoleRepository repository) : Handler(unitOfWork)
{
    public async Task<OneOf<Success, SupplierNotFound, ProductNotFound, NotFound>> Handle(AddProductCommand command)
    {
        var sp = new SupplierProduct(new(command.ProductId, command.SupplierId), command.Cost);

        
        var result = await repository.AddProductToSupplier(sp);

        if(result.ProductFound && result.SupplierFound)
            await SaveChangesAsync();

        return result switch
        {
            (false, true) => new SupplierNotFound(),
            (true, false) => new ProductNotFound(),
            (false, false) => new NotFound(),
            _ => new Success()
        };
    }
}