using OneOf;
using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Application.Products.Contracts;
using YHMIS.Product.Application.Products.Dtos;
using YHMIS.Product.Application.UnitOfMeasure.Contracts;
using YHMIS.Product.Application.Categories.Contrats;
using YHMIS.Product.Application.Products.Mappers;
using YHMIS.Shared.Abstractions;
using OneOf.Types;
using YHMIS.Product.Application.Brands.Dtos;
using YHMIS.Shared.Application.Abstractions;

namespace YHMIS.Product.Application.Products.UseCases.Create;

public sealed class CreateProductHandler(
    IProductRepository products,
    IBrandRepository brands,
    ICategoryRepository categories,
    IUnitOfMeasureRepository unitsOfMeasure,
    IUnitOfWork unitOfWork) : Handler(unitOfWork)
{
    public async Task<OneOf<Success<ProductDto>, Shared.Results.Error>> HandleAsync(CreateCommand command,CancellationToken token) 
    {
        var brand  = command.Brand is not null 
            ? await brands.GetByIdAsync(command.Brand.Id)
            : null;

        var category = command.Category is not null
            ? await categories.GetByIdAsync(command.Category.Id)
            : null;

        var um = command.UnitOfMeasure is not null
            ? await unitsOfMeasure.GetByIdAsync(command.UnitOfMeasure.Id)
            : null;

        if (category is null)
            return new Shared.Results.Error("Product.Invalid.Category", "Product is expected to have a valid category");
            
        if (um is null)
            return new Shared.Results.Error("Product.Invalid.UnitOfMeasure", "Product is expected to have a valid unit of measure");

        if (await products.ExistsAsync(command.SKU))
            return new Shared.Results.Error("Product.Conflict.SKU", "A product with this SKU already exists");

        var operation = Domain.Products.ProductOperations.Create(default,command.Name,command.SKU,um!,category!,brand!,command.Description,default);

        if(operation.HasError)
            return operation.Error ?? throw new Exception("UNEXPECTED EXCEPTION; Error from result must be not null");

        await products.AddAsync(operation.Value!);
        
        await SaveChangesAsync(token);

        var p = await products.GetLastAsync();

        return new Success<ProductDto>(p.ToDto());
    }
}
