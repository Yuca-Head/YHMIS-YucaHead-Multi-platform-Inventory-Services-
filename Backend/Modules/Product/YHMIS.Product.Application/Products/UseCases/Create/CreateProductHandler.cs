using OneOf;
using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Application.Products.Contracts;
using YHMIS.Product.Application.Products.Dtos;
using YHMIS.Product.Application.UnitsOfMeasure.Contracts;
using YHMIS.Product.Application.Products.Mappers;
using YHMIS.Shared.Abstractions;
using OneOf.Types;
using YHMIS.Product.Application.Brands.Dtos;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Product.Application.Categories.Contracts;
using YHMIS.Product.Application.Results;
using YHMIS.Product.Domain.Brands;

namespace YHMIS.Product.Application.Products.UseCases.Create;

public sealed class CreateProductHandler(
    IProductRepository products,
    IBrandRepository brands,
    ICategoryRepository categories,
    IUnitOfMeasureRepository unitsOfMeasure,
    IUnitOfWork unitOfWork) : Handler(unitOfWork)
{
    public async Task<OneOf<Success<int>, CategoryNotFound, UnitOfMeasureNotFound, BrandNotFound, 
    Shared.Results.Error>> HandleAsync
    (CreateCommand command, CancellationToken token) 
    {

        Brand? brand = command.BrandId is null? await brands.GetDefault():
        await brands.GetByIdAsync(command.BrandId.Value);

        var category = await categories.GetByIdAsync(command.CategoryId);

        var um = await unitsOfMeasure.GetByIdAsync(command.UnitOfMeasureId);

        if (category is null)
            return new CategoryNotFound();
            
        if (um is null)
            return new UnitOfMeasureNotFound();
        
        if(brand is null)
            return new BrandNotFound();

        if (await products.ExistsAsync(command.SKU))
            return new Shared.Results.Error("Product.Conflict.SKU", "A product with this SKU already exists");

        var operation = 
        Domain.Products.ProductOperations.Create
        (default, command.Name, command.SKU, um, category, brand, command.Description, default);

        if(operation.HasError)
            return operation.Error ?? throw new Exception("UNEXPECTED EXCEPTION; Error from result must be not null");

        var id = await products.AddAsync(operation.Value!);
        
        await SaveChangesAsync(token);

        return new Success<int>(id);
    }
}
