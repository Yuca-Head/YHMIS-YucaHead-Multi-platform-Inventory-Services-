using Microsoft.EntityFrameworkCore;
namespace Shared.Infrastructure.PostgreSQL.Persistence;


public sealed class YhmisDbContext(
    DbContextOptions<YhmisDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(YhmisDbContext).Assembly);
    }
}