namespace YHMIS.Product.Application.UnitOfMeasure.Contracts;

public interface IUnitOfMeasureRepository
{
    Task<Domain.UnitsOfMeasure.UnitOfMeasure> AddAsync(Domain.UnitsOfMeasure.UnitOfMeasure unitOfMeasure);
    Task<Domain.UnitsOfMeasure.UnitOfMeasure?> GetByIdAsync(int id);
}