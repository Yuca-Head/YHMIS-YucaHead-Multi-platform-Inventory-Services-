using Microsoft.Extensions.DependencyInjection;
using YHMIS.Product.Application.Brands.UseCases.Get;
using YHMIS.Product.Application.Brands.UseCases.GetByKey;
using YHMIS.Product.Application.Categories.UseCases.Create;
using YHMIS.Product.Application.Categories.UseCases.GetByKey;
using YHMIS.Product.Application.Categories.UseCases.GetPage;
using YHMIS.Product.Application.Products.UseCases.Create;
using YHMIS.Product.Application.Products.UseCases.GetByKey;
using YHMIS.Product.Application.UnitsOfMeasure.UseCases.Create;
using YHMIS.Product.Application.UnitsOfMeasure.UseCases.Get;
using BrandCreator = YHMIS.Product.Application.Brands.UseCases.Create;

namespace YHMIS.Product.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddProductApplication(this IServiceCollection services)
    {
        //product
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<GetProductByKeyHandler>();

        //brand
        services.AddScoped<GetBrandByKeyHandler>();
        services.AddScoped<GetBrands>();
        services.AddScoped<BrandCreator.CreateHandler>();

        //category
        services.AddScoped<GetCategoryByKeyHandler>();
        services.AddScoped<CreateCategoryHandler>();
        services.AddScoped<CategoryPaged>();

        //UM    
        services.AddScoped<GetUMHandler>();
        services.AddScoped<CreateHandler>();    
        
        return services;
    }
}