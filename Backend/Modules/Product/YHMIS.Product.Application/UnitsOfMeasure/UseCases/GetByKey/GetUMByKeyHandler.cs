using OneOf.Types;
using OneOf;
using YHMIS.Product.Application.UnitOfMeasure.Contracts;

namespace YHMIS.Product.Application.Brands.UseCases.GetByKey;

public sealed class GetUMByKeyHandler(IUnitOfMeasureRepository repository) 
{
    public async Task<OneOf<Success<Domain.UnitsOfMeasure.UnitOfMeasure>,NotFound>> Get(int id)
    {
        var um = await repository.GetByIdAsync(id);

        if (um is null)
            return new NotFound();

        return new Success<Domain.UnitsOfMeasure.UnitOfMeasure>(um);
    }   
}
