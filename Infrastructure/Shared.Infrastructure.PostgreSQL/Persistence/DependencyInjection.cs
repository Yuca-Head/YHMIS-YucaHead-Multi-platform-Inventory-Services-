using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.PostgreSQL.UnitsOfWork;
using YHMIS.Shared.Application.Abstractions;

namespace Shared.Infrastructure.PostgreSQL.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection  AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<YhmisDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("Default"));
            options.EnableSensitiveDataLogging(true);
        });
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}