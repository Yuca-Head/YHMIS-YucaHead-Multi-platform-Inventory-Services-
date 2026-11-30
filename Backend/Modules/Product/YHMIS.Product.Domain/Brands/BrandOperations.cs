using YHMIS.Shared.Results;

namespace YHMIS.Product.Domain.Brands;


public static class BrandOperations
{
    /// <summary>
    /// Crea una nueva marca y valida sus propiedades iniciales.
    /// </summary>
    /// <returns>
    /// Si los parámetros son válidos, devuelve la nueva marca.
    /// De lo contrario, devuelve un error.
    /// </returns>
    public static Result<Brand> Create(int id, string name)
    {
        var nameRule = Error.FromNameRule(name, nameof(Brand));

        if (nameRule.HasValue)
            return Result<Brand>.Failure(nameRule.Value);

        return Result<Brand>.Success(new Brand(id, name));
    }

    /// <summary>
    /// Cambia el nombre de una marca.
    /// </summary>
    /// <returns>
    /// Si el nuevo nombre es válido, devuelve la misma marca con el nombre actualizado.
    /// De lo contrario, devuelve un error.
    /// </returns>
    public static Result<Brand> ChangeName(this Brand brand, string newName)
    {
        var nameRule = Error.FromNameRule(newName, nameof(Brand));

        if (nameRule.HasValue)
            return Result<Brand>.Failure(nameRule.Value);
        
        brand.Name = newName;

        return Result<Brand>.Success(brand);
    }

}
