using YHMIS.Product.Application.Brands.Dtos;
using YHMIS.Product.Domain.Brands;

namespace YHMIS.Product.Application.Mappers;

public static class BrandMappers
{
    public static BrandDto ToDto(this Domain.Brands.Brand brand)
    => new(brand.Key,brand.Name);
    
}