using YHMIS.Product.Domain.Brands;
using YHMIS.Product.Domain.Categories;
using YHMIS.Product.Domain.UnitsOfMeasure;
using YHMIS.Shared.Abstractions;

namespace YHMIS.Product.Domain.Products;

public class Product : IEntity<int>
{
    public const int SkuMaxLength = 8;
    internal Product(int id, string name, string sku, UnitOfMeasure unitOfMeasure, Category category,
    Brand? brand, string? description, bool isActive = true)
    {
        Key = id;
        Name = name;
        SKU = sku;
        UnitOfMeasure = unitOfMeasure;
        Category = category;
        Brand = brand ?? null;
        Description = description;
        IsActive = isActive;
    }

    private Product(){}

    public int Key {get; private init;} = -1;

    /// <summary>
    /// Can change Creation out of this class for creation purposes.
    /// </summary>
    public DateTimeOffset CreatedAt {get; init;}
    public UnitOfMeasure UnitOfMeasure {get; internal set;}
    public Category Category {get; internal set;}
    public Brand? Brand {get; internal set;}
    public string Name {get; internal set => field = value.Trim();} = "";
    public string SKU {get; internal set => field = value.Trim();} = "";
    public string? Description {get; set => field = value?.Trim();} = "";
    public bool IsActive {get; internal set;} = true;

}