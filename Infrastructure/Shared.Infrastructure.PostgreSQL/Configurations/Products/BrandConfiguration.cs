using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using T = YHMIS.Product.Domain;

namespace YHMIS.Infrastructure.configuration.products;

public sealed class BrandConfiguration : IEntityTypeConfiguration<T.Brands.Brand>
{
    public void Configure(EntityTypeBuilder<T.Brands.Brand> builder)
    {
        builder.ToTable ("Brands","Products");

        builder.HasKey(x => x.Key);

        builder.Property(x => x.Key)
        .HasColumnName("Id")
        .ValueGeneratedOnAdd();
        
        builder.HasIndex(x => x.Name).IsUnique();
    }
}