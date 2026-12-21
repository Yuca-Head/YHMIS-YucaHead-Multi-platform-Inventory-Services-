using OneOf.Types;
using OneOf;
using YHMIS.Product.Application.UnitsOfMeasure.Contracts;
using YHMIS.Product.Application.UnitsOfMeasure.Dtos;
using YHMIS.Product.Application.Mappers;

namespace YHMIS.Product.Application.UnitsOfMeasure.UseCases.Get;

public sealed class GetUMHandler(IUnitOfMeasureRepository repository)
{
    public async Task<OneOf<Success<UnitOfMeasureDto>, NotFound>> Get(int id)
    {
        var um = await repository.GetByIdAsync(id);

        if (um is null)
            return new NotFound();

        return new Success<UnitOfMeasureDto>(um.ToDto());
    }   

    public async Task<IEnumerable<UnitOfMeasureDto>> Get()
    => (await repository.GetEverythingAsync().ToListAsync()).Select(x => x.ToDto()); 
    
}
