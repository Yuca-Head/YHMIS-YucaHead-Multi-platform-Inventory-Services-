using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Infrastructure.Persistence;
using YHMIS.Thirdparty.Infrastructure.Repositories;

namespace YHMIS.Thirdparty.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddThirdpartyInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        services.AddDbContext<ThirdpartyDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Default")));
        services.AddScoped<IThirdpartyRepository, ThirdpartyRepository>();
        services.AddScoped<IThirdpartyRoleRepository, ThirdpartyRoleRepository>();
        return services;
    }
}