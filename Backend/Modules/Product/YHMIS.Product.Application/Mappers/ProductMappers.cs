using YHMIS.Product.Application.Mappers;
using YHMIS.Product.Application.Products.Dtos;

namespace YHMIS.Product.Application.Products.Mappers;


public static class ProductMappers
{
    public static ProductDto ToDto(this Domain.Products.Product product)
    => new(product.Key,product.Name,product.SKU,product.Description ?? "",product.Category.ToDto(),product.Brand is null ? null : product.Brand.ToDto(),product.UnitOfMeasure.ToDto());
}