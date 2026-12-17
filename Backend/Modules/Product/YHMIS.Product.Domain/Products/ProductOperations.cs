using YHMIS.Product.Domain.Brands;
using YHMIS.Product.Domain.Categories;
using YHMIS.Product.Domain.UnitsOfMeasure;
using YHMIS.Shared.Results;

namespace YHMIS.Product.Domain.Products;


public static class ProductOperations
{


    /// <summary>
    /// Creates a new product and validates its inital properties.
    /// </summary>
    /// <returns>If parameters are valid: New product. Else: Error</returns>
    public static Result<Product> Create(int id, string name, string sku,
    UnitOfMeasure unitOfMeasure, Category category, Brand? brand, string? description, bool isActive = true)
    {
        if(id < 0)
            return Result<Product>.Failure(new("Product.Invalid.Id", "Id cannot be negative"));
        
        var invalidName = Error.FromNameRule(name, nameof(Product));

        if(invalidName.HasValue)
            return Result<Product>.Failure(invalidName.Value);

        var invalidSKU = SkuRules(sku);

        if(invalidSKU.HasValue)
            return Result<Product>.Failure(invalidSKU.Value);
        
        return Result<Product>.Success(new(id, name, sku, unitOfMeasure, category, brand ?? null, description, isActive));
    }


    /// <summary>
    /// Changes the name of a product.
    /// </summary>
    /// <returns>If newName is valid returns the same product with new name. Else: Error.</returns>
    public static Result<Product> ChangeName(this Product product, string newName)
    {
        var invalidName = Error.FromNameRule(newName, nameof(Product));
        if(invalidName.HasValue)
            return Result<Product>.Failure(invalidName.Value);
        
        product.Name = newName;
        return Result<Product>.Success(product);
    }

    public static Product ChangeUnitOfMeasure(this Product product, UnitOfMeasure newUnitOfMeasure)
    {
        product.UnitOfMeasure = newUnitOfMeasure;
        return product;
    }

    public static Product ChangeState(this Product product, bool isActive)
    {
        product.IsActive = isActive;

        return product;
    }
    public static Product ChangeBrand(this Product product, Brand newBrand)
    {
        product.Brand = newBrand;
        return product;
    }
    private static Error? SkuRules(string sku)
    {

        if(string.IsNullOrWhiteSpace(sku))  
            return new Error("Product.Invalid.SKU", "SKU cannot be empty");
            
        if(sku.Length != Product.SkuMaxLength)
            return new Error("Prodcut.Invalid.SkuLength", "SKU length must be 8");
        
        return null;
    }

}