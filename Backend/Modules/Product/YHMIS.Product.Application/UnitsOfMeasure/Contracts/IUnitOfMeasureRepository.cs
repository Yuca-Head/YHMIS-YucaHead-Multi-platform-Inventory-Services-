namespace YHMIS.Product.Application.UnitOfMeasure.Contracts;

public interface IUnitOfMeasureRepository
{
    Task<Domain.UnitsOfMeasure.UnitOfMeasure> AddAsync();
    Task<Domain.UnitsOfMeasure.UnitOfMeasure> GetByIdAsync(int id);
}