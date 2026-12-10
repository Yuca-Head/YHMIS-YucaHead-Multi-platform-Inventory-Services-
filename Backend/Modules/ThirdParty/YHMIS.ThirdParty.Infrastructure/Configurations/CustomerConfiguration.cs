using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;

namespace YHMIS.Thirdparty.Infrastructure.Configurations;

public sealed class CustomerConfiguration :
IEntityTypeConfiguration<CustomerRole>
{
    public void Configure(EntityTypeBuilder<CustomerRole> builder)
    {
        builder.ToTable("CustomerRoles");
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).
        HasColumnName("ThirdPartyRoleId");


        builder.HasOne(x => x.Role)
        .WithOne()
        .HasForeignKey<CustomerRole>(x => x.Key);
    }
}