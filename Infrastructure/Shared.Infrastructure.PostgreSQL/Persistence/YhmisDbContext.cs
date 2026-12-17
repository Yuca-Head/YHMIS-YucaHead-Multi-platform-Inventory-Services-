using Microsoft.EntityFrameworkCore;
using YHMIS.Product.Domain.Brands;
using YHMIS.Product.Domain.Categories;
using YHMIS.Product.Domain.Products;
using YHMIS.Product.Domain.UnitsOfMeasure;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;
using YHMIS.Thirdparty.Domain.Thirdparties;
namespace Shared.Infrastructure.PostgreSQL.Persistence;


public sealed class YhmisDbContext(
    DbContextOptions<YhmisDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products {get; set;}
    public DbSet<Brand> Brands {get; set;}
    public DbSet<Category> Categories {get; set;}
    public DbSet<UnitOfMeasure> UnitsOfMeasure {get; set;}


    public DbSet<Thirdparty> Thirdparty {get;set;}
    public DbSet<ThirdpartyRole> Roles {get; set;}
    public DbSet<CustomerRole> Customers {get; set;}
    public DbSet<SupplierRole> Suppliers {get; set;} 
    public DbSet<SupplierProduct> SupplierProducts {get; set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(YhmisDbContext).Assembly);
    }
}