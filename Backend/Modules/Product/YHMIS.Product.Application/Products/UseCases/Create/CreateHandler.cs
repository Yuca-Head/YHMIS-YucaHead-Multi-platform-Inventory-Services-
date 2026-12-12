using OneOf;
using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Application.Products.Contracts;
using YHMIS.Product.Application.Products.Dtos;
using YHMIS.Product.Application.UnitOfMeasure.Contracts;
using YHMIS.Product.Application.Categories.Contrats;
using YHMIS.Product.Application.Products.Mappers;

namespace YHMIS.Product.Application.Products.UseCases.Create;

public sealed class CreateProductHandler(
    IProductRepository products,
    IBrandRepository brands,
    ICategoryRepository categories,
    IUnitOfMeasureRepository unitsOfMeasure)
{
    public async Task<OneOf<ProductDto, Shared.Results.Error>> HandleAsync(CreateCommand command)
    {
        var brandTask    = brands.GetByIdAsync(command.Brand.Id);
        var categoryTask = categories.GetByIdAsync(command.Category.Id);
        var umTask       = unitsOfMeasure.GetByIdAsync(command.UnitOfMeasure.Id);

        await Task.WhenAll(brandTask, categoryTask, umTask);

        var brand    = await brandTask;
        var category = await categoryTask;
        var um       = await umTask;

        if (category is null)
            return new Shared.Results.Error("Product.Invalid.Category", "Product is expected to have a valid category");
        if (um is null)
            return new Shared.Results.Error("Product.Invalid.UnitOfMeasure", "Product is expected to have a valid unit of measure");

        if (await products.ExistsAsync(command.SKU))
            return new Shared.Results.Error("Product.Conflict.SKU", "A product with this SKU already exists");

        var operation = Domain.Products.ProductOperations.Create(default,command.Name,command.SKU,um,category,brand,command.Description,default);

        //lo copie de thirdparty
        if(operation.HasError)
            return operation.Error ?? throw new Exception("UNEXPECTED EXCEPTION; Error from result must be not null");

        await products.AddAsync(operation.Value!);

        return operation.Value!.ToDto();
    }
}
