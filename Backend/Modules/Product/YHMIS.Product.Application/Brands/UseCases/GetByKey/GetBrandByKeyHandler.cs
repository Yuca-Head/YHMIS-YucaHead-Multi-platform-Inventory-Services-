using OneOf.Types;
using OneOf;
using YHMIS.Product.Application.Brands.Contracts;

namespace YHMIS.Product.Application.Brands.UseCases.GetByKey;

public class GetBrandByKeyHandler(IBrandRepository repository)
{
    public async Task<OneOf<Success<Domain.Brands.Brand>,NotFound>> Get(int id)
    {
        var um = await repository.GetByIdAsync(id);

        if (um is null)
            return new NotFound();

        return new Success<Domain.Brands.Brand>(um);
    }   
}
