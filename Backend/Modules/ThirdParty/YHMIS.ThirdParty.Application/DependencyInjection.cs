using Microsoft.Extensions.DependencyInjection;
using YHMIS.Thirdparty.Application.Thirdparties.UseCases.Create;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;

namespace YHMIS.Thirdparty.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddThirdpartyApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateHandler>();
        services.AddScoped<AssignRoleHandler>();
        return services;
    }
}