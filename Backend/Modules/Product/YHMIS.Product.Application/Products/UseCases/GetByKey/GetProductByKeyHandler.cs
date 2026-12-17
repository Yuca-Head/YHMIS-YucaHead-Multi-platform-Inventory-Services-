

using OneOf.Types;
using OneOf;
using YHMIS.Product.Application.Products.Dtos;
using YHMIS.Shared.Abstractions;
using YHMIS.Product.Application.Products.Contracts;
using YHMIS.Product.Application.Products.Mappers;

namespace YHMIS.Product.Application.Products.UseCases.GetByKey;

public sealed class GetProductByKeyHandler
(
    IUnitOfWork unitOfWork,
    IProductRepository productRepository
) : Hanlder(unitOfWork)
{
    public async Task<OneOf<Success<ProductDto>,NotFound,Shared.Results.Error>> GetProductByKeyAsync(int id)
    {
        if(id is <= 0)
            return new Shared.Results.Error("Id is no valid","Product id is supposed to be higher than zero");
         
        var result = await productRepository.GetByKeyAsync(id) ?? null;

        return result is not null 
        ? new Success<ProductDto>(result!.ToDto())
        : new NotFound();
        
    }
}