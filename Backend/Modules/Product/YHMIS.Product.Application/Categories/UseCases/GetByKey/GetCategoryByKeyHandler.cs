using OneOf.Types;
using OneOf;
using YHMIS.Product.Application.Categories.Contrats;

namespace YHMIS.Product.Application.Categories.UseCases.GetByKey;

public class GetCategoryByKeyHandler(ICategoryRepository repository) 
{
    public async Task<OneOf<Success<Domain.Categories.Category>,NotFound>> Get(int id)
    {
        var c = await repository.GetByIdAsync(id);

        if (c is null)
            return new NotFound();

        return new Success<Domain.Categories.Category>(c);
    }   
}
