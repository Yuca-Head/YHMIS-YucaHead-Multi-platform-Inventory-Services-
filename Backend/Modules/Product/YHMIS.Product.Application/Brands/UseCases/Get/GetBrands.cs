using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Application.Brands.Dtos;
using YHMIS.Product.Application.Mappers;

namespace YHMIS.Product.Application.Brands.UseCases.Get;

public sealed class GetBrands (IBrandRepository repository)
{
    public async IAsyncEnumerable<BrandDto> Get()
    {
        await foreach (var brand in repository.GetEveryting())
            yield return brand.ToDto();
    }
}