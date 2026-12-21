using YHMIS.Product.Application.Brands.Dtos;
using YHMIS.Product.Application.Categories.Dtos;
using YHMIS.Product.Application.UnitsOfMeasure.Dtos;

namespace YHMIS.Product.Application.Products.Dtos;

//
public sealed record ProductDto(int Id,string Name,string SKU,string Description,
CategoryDto CategoryDto,BrandDto BrandDto, UnitOfMeasureDto UMDto);