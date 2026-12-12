
using YHMIS.Shared.Results;

namespace YHMIS.Product.Domain.UnitsOfMeasure;


public static class UnitOfMeasureOperations
{
    /// <summary>
    /// Crea una nueva unidad de medida y valida sus propiedades iniciales.
    /// </summary>
    /// <returns>
    /// Si los parámetros son válidos, devuelve la nueva unidad de medida.
    /// De lo contrario, devuelve un error.
    /// </returns>
    public static Result<UnitOfMeasure> Create(int id, string name,string? abreviattion)
    {
        if (id < 0)
            return Result<UnitOfMeasure>.Failure(
                new Error("UnitOfMeasure.Invalid.Id", "Id cannot be negative"));

        var nameRule = Error.FromNameRule(name, nameof(UnitOfMeasure));


        return nameRule.HasValue ? Result<UnitOfMeasure>.Failure(nameRule.Value)
        : Result<UnitOfMeasure>.Success(new UnitOfMeasure(id, name,abreviattion ?? ""));
    }
    
    /// <summary>
    /// Cambia el nombre de una unidad de medida.
    /// </summary>
    /// <returns>
    /// Si el nuevo nombre es válido, devuelve la misma unidad de medida con el nombre actualizado.
    /// De lo contrario, devuelve un error.
    /// </returns>
    public static Result<UnitOfMeasure> ChangeName(
        this UnitOfMeasure unitOfMeasure, string newName)
    {
        var nameRule = Error.FromNameRule(newName, nameof(UnitOfMeasure));

        unitOfMeasure.Name = newName;

        return nameRule.HasValue ? Result<UnitOfMeasure>.Failure(nameRule.Value) : Result<UnitOfMeasure>.Success(
        unitOfMeasure);
    }
}
