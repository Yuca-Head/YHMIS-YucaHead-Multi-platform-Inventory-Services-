using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Product.Domain.Products;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;
namespace Shared.Infrastructure.PostgreSQL.Configurations.Thirdparty;
public sealed class SupplierConfiguration :
IEntityTypeConfiguration<SupplierRole>
{
    public void Configure(EntityTypeBuilder<SupplierRole> builder)
    {
        builder.ToTable("SupplierRoles", "ThirdParties");

        builder.HasKey(x => x.Key);

        builder.Property(x => x.Key)
            .HasColumnName("ThirdPartyRoleId");

        builder.HasOne(x => x.Role)
            .WithOne()
            .HasForeignKey<SupplierRole>(x => x.Key);
    }
}