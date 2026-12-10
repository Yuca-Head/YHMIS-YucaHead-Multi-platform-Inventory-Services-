using Microsoft.EntityFrameworkCore;

namespace YHMIS.Thirdparty.Infrastructure.Persistence;


public sealed class ThirdpartyDbContext(DbContextOptions<ThirdpartyDbContext> options)
: DbContext(options)
{

    public DbSet<Domain.Thirdparties.Thirdparty> Thirdparty {get;set;}
    public DbSet<Domain.Roles.ThirdpartyRole> Roles {get; set;}
    public DbSet<Domain.Roles.CustomerRole.CustomerRole> Customers {get; set;}
    public DbSet<Domain.Roles.SupplierRole.SupplierRole> Suppliers {get; set;} 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Thirdparties");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ThirdpartyDbContext).Assembly);
        
    }
}