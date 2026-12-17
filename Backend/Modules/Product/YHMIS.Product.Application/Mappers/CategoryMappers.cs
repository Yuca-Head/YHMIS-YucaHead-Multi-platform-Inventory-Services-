using YHMIS.Product.Application.Categories.Dtos;

namespace YHMIS.Product.Application.Mappers;

public static class CategoryMappers
{
    public static CategoryDto ToDto(this Domain.Categories.Category category)
    => new(category.Key,category.Name);
}