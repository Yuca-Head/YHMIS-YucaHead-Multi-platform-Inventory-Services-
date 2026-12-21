using Microsoft.Extensions.DependencyInjection;
using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Application.Categories.Contracts;
using YHMIS.Product.Application.Products.Contracts;
using YHMIS.Product.Application.UnitsOfMeasure.Contracts;
using YHMIS.Product.Infrastructure.Repositories;

namespace YHMIS.Product.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddProductInfrastructure(this IServiceCollection collection)
    {
        collection.AddScoped<ICategoryRepository , CategoryRepository>();
        collection.AddScoped<IBrandRepository , BrandRepository>();
        collection.AddScoped<IProductRepository , ProductRepository>();
        collection.AddScoped<IUnitOfMeasureRepository , UnitOfMeasureRepository>();
        return collection;
    }

}
