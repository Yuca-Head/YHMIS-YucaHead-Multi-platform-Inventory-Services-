
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YHMIS.Product.Domain.Products;
using T = YHMIS.Product.Domain;

public class ProductConfiguration : IEntityTypeConfiguration<T.Products.Product>
{
    public void Configure(EntityTypeBuilder<T.Products.Product> builder)
    {   
        builder.ToTable("Products", "Products");

        builder.HasKey(x => x.Key);

        builder.Property(x => x.Key).
            HasColumnName("Id");

        builder.HasIndex(X => X.SKU)
            .IsUnique();

        builder.Property(x => x.IsActive)
            .HasColumnName("Status") 
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedAt")
            .HasDefaultValue(DateTimeOffset.UtcNow)
            .IsRequired();


        //RELATIONS
        //Brands
        builder.HasOne(x => x.Brand)
            .WithMany()
            .HasForeignKey("BrandId")
            .HasConstraintName("FK_Products_Brands")
            .IsRequired(false);

        builder.Property<int?>("BrandId")
            .HasColumnName("BrandId")
            .IsRequired(false);

        //Category
        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey("CategoryId")
            .HasConstraintName("FK_Products_Categories");

        builder.Property<int>("CategoryId")
            .HasColumnName("CategoryId");

        //UM
        builder.HasOne(x => x.UnitOfMeasure)
            .WithMany()
            .HasForeignKey("UnitOfMeasureId")
            .HasConstraintName("FK_Products_UnitsOfMeasure");

        builder.Property<int>("UnitOfMeasureId")
            .HasColumnName("UnitOfMeasureId");


    }
}