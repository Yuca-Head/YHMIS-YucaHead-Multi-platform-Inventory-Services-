using Microsoft.EntityFrameworkCore;
using YHMIS.Product.Domain.Brands;
using YHMIS.Product.Domain.Categories;
using YHMIS.Product.Domain.Products;
using YHMIS.Product.Domain.UnitsOfMeasure;

namespace Shared.Infrastructure.PostgreSQL.Persistence;

public sealed class YhmisDbContext(
    DbContextOptions<YhmisDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products {get; set;}
    public DbSet<Brand> Brands {get; set;}
    public DbSet<Category> Categories {get; set;}
    public DbSet<UnitOfMeasure> UnitsOfMeasure {get; set;}
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(YhmisDbContext).Assembly);
    }
}