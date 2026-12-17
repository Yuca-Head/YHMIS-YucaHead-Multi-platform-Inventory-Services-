using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using T = YHMIS.Product.Domain;

namespace YHMIS.Infrastructure.configuration.products;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<T.Categories.Category>
{
    public void Configure(EntityTypeBuilder<T.Categories.Category> builder)
    {
        builder.ToTable ("Categories","Products");
        builder.HasKey(X => X.Key);
        
        builder.Property(x => x.Key).HasColumnName("Id");
        builder.HasIndex("Name").IsUnique();
    }
}