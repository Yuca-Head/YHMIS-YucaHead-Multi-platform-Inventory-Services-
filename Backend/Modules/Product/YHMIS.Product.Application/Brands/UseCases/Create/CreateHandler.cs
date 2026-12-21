using OneOf;
using OneOf.Types;
using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Domain.Brands;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Application.Results;

namespace YHMIS.Product.Application.Brands.UseCases.Create;

public sealed class CreateHandler(IBrandRepository repository, IUnitOfWork uow) : Handler(uow)
{
    public async Task<OneOf<Success<int>, AlreadyExists, Shared.Results.Error>> Handle(string name)
    {
        if(await repository.Exists(name))
            return new AlreadyExists();

        var operation = BrandOperations.Create(0, name);

        if(operation.HasError)
            return operation.Error.Value;

        var id = await repository.AddAsync(operation.Value!);

        await SaveChangesAsync();  

        return new Success<int>(id);
    }
}