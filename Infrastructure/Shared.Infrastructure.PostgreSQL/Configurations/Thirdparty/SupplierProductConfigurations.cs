using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Product.Domain.Products;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;

namespace Shared.Infrastructure.PostgreSQL.Configurations.Thirdparty;

public sealed class SupplierProductConfigurations : IEntityTypeConfiguration<SupplierProduct>
{
public void Configure(EntityTypeBuilder<SupplierProduct> builder)
    {
        builder.ToTable("SupplierProducts", "ThirdParties", table => 
            table.HasCheckConstraint(
            "CHK_SupplierProducts_ProductCost",
            "\"ProductCost\" >= 0"));

        builder.Ignore(x => x.Key);

        builder.HasKey(x => new { x.SupplierId, x.ProductId });

        builder.Property(x => x.SupplierId)
            .HasColumnName("SupplierId");

        builder.Property(x => x.ProductId)
            .HasColumnName("ProductId");

        builder.Property(x => x.Cost)
            .HasColumnName("ProductCost")
            .HasPrecision(18, 4);

        builder.HasOne<SupplierRole>()
            .WithMany()
            .HasForeignKey(x => x.SupplierId);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(x => x.ProductId);
    }
}