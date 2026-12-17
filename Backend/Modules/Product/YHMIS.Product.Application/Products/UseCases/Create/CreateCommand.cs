using YHMIS.Product.Application.Brands.Dtos;
using YHMIS.Product.Application.Categories.Dtos;
using YHMIS.Product.Application.UnitsOfMeasure.Dtos;

namespace YHMIS.Product.Application.Products.UseCases.Create;
public sealed record CreateCommand(string Name,string SKU,string? Description,CategoryDto Category,
BrandDto? Brand,UnitOfMeasureDto UnitOfMeasure);