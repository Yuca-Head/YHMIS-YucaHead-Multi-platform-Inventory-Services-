using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;

namespace Shared.Infrastructure.PostgreSQL.Configurations.Thirdparty;

public sealed class CustomerConfiguration :
IEntityTypeConfiguration<CustomerRole>
{
    public void Configure(EntityTypeBuilder<CustomerRole> builder)
    {
        builder.ToTable("CustomerRoles", "Thirdparties");
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).
        HasColumnName("ThirdPartyRoleId");


        builder.HasOne(x => x.Role)
        .WithOne()
        .HasForeignKey<CustomerRole>(x => x.Key);
    }
}