using OneOf.Types;
using OneOf;
using YHMIS.Shared.Abstractions;
using YHMIS.Product.Application.Categories.Contrats;
using YHMIS.Shared.Application.Abstractions;

namespace YHMIS.Product.Application.Categories.UseCases.GetByKey;

public class GetCategoryByKeyHandler(ICategoryRepository repository, IUnitOfWork unitOfWork) : Handler(unitOfWork)
{
    public async Task<OneOf<Success<Domain.Categories.Category>,NotFound>> Get(int id)
    {
        var c = await repository.GetByIdAsync(id);

        if (c is null)
            return new NotFound();

        return new Success<Domain.Categories.Category>(c);
    }   
}
