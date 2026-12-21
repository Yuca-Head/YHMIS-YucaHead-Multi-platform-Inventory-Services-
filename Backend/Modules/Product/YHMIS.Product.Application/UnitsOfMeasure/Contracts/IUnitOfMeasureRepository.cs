namespace YHMIS.Product.Application.UnitsOfMeasure.Contracts;

public interface IUnitOfMeasureRepository
{
    Task<int> AddAsync(Domain.UnitsOfMeasure.UnitOfMeasure unitOfMeasure);
    Task<Domain.UnitsOfMeasure.UnitOfMeasure?> GetByIdAsync(int id);

    /// <summary>
    /// Returns every unit of measure, returns everything beacuse is not expected many UM.
    /// </summary>
    /// <returns>Every unit of measure.</returns>
    IAsyncEnumerable<Domain.UnitsOfMeasure.UnitOfMeasure> GetEverythingAsync();

    Task<Domain.UnitsOfMeasure.UnitOfMeasure> GetDefault();

    Task<bool> NameExists(string name);
    Task<bool> AbbreviationExists(string abb);
    Task<bool> Exists(int id);
}