using Microsoft.Extensions.DependencyInjection;
using YHMIS.Thirdparty.Application.Thirdparties.UseCases.Create;
using YHMIS.Thirdparty.Application.Thirdparties.UseCases.Get;
using YHMIS.Thirdparty.Application.Thirdparties.UseCases.GetWithRoles;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;
using YHMIS.ThirdParty.Application.ThirdpartyRoles.UseCases.Supplier.AddProduct;
using YHMIS.ThirdParty.Application.ThirdpartyRoles.UseCases.Supplier.GetSupplierProductPage;
using Roles = YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases;
namespace YHMIS.Thirdparty.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddThirdpartyApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateHandler>();
        services.AddScoped<AssignRoleHandler>();
        services.AddScoped<GetHandler>();
        services.AddScoped<Roles.Get.GetHandler>();
        services.AddScoped<GetWithRolesHandler>();
        services.AddScoped<GetSupplierProductPageHandler>();
        services.AddScoped<AddProductHandler>();
        return services;
    }
}