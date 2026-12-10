using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;

namespace YHMIS.Thirdparty.Infrastructure.Configurations;

public sealed class RoleConfiguration :
IEntityTypeConfiguration<Domain.Roles.ThirdpartyRole>
{
    public void Configure(EntityTypeBuilder<Domain.Roles.ThirdpartyRole> builder)
    {
        builder.ToTable("ThirdPartyRoles");
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).
        HasColumnName("ThirdPartyId");
        builder.Property(x => x.IsActive)
        .HasColumnName("Status");
    }
}