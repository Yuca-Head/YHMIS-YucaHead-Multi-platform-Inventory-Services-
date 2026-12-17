using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Product.Domain.UnitsOfMeasure;
using T = YHMIS.Product.Domain;

namespace YHMIS.Infrastructure.configuration.products;

public sealed class UnitOfMeasureConfiguration : IEntityTypeConfiguration<T.UnitsOfMeasure.UnitOfMeasure>
{
    public void Configure(EntityTypeBuilder<T.UnitsOfMeasure.UnitOfMeasure> builder)
    {
        builder.ToTable ("UnitsOfMeasure","Products");
        builder.HasKey(X => X.Key);

        builder.Property(x => x.Key).HasColumnName("Id");
        builder.HasIndex(x => x.Name).IsUnique();

        builder.Property(x => x.Abreviattion).HasColumnName("Abbreviation").HasMaxLength(5);
        builder.HasIndex(x => x.Abreviattion).IsUnique().AreNullsDistinct();

    }
}