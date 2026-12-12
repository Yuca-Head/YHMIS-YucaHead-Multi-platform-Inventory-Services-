using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;

namespace Shared.Infrastructure.PostgreSQL.Configurations.Thirdparty;

public sealed class RoleConfiguration :
IEntityTypeConfiguration<ThirdpartyRole>
{
    public void Configure(EntityTypeBuilder<ThirdpartyRole> builder)
    {
        builder.ToTable("ThirdPartyRoles","Thirdparties");
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).
        HasColumnName("ThirdPartyId");
        builder.Property(x => x.IsActive)
        .HasColumnName("Status");
    }
}