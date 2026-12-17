using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tpdom = YHMIS.Thirdparty.Domain;

namespace Shared.Infrastructure.PostgreSQL.Configurations.Thirdparty;


public sealed class ThirdpartyConfiguration :
IEntityTypeConfiguration<Tpdom.Thirdparties.Thirdparty>
{
    public void Configure(EntityTypeBuilder<Tpdom.Thirdparties.Thirdparty> builder)
    {
        builder.ToTable("Thirdparties", "Thirdparties");
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).
        HasColumnName("Id");
    }
}