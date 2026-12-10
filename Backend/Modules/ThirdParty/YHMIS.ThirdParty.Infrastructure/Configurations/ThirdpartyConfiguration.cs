using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace YHMIS.Thirdparty.Infrastructure.Configurations;


public sealed class ThirdpartyConfiguration :
IEntityTypeConfiguration<Domain.Thirdparties.Thirdparty>
{
    public void Configure(EntityTypeBuilder<Domain.Thirdparties.Thirdparty> builder)
    {
        builder.ToTable("Thirdparties");
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).
        HasColumnName("Id");
    }
}