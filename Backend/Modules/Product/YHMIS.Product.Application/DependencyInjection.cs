using Microsoft.Extensions.DependencyInjection;
using YHMIS.Product.Application.Brands.UseCases.GetByKey;
using YHMIS.Product.Application.Categories.UseCases.GetByKey;
using YHMIS.Product.Application.Products.UseCases.Create;
using YHMIS.Product.Application.Products.UseCases.GetByKey;

namespace YHMIS.Product.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddProductApplication(this IServiceCollection collection)
    {
        //product
        collection.AddTransient<CreateProductHandler>();
        collection.AddTransient<GetProductByKeyHandler>();

        //brand
        collection.AddTransient<GetBrandByKeyHandler>();

        //category
        collection.AddTransient<GetCategoryByKeyHandler>();

        //UM
        collection.AddTransient<GetUMByKeyHandler>();
        
        return collection;
    }
}