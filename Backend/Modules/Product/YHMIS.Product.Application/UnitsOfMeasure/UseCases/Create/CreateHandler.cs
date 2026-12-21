using OneOf;
using OneOf.Types;
using YHMIS.Product.Application.UnitsOfMeasure.Contracts;
using YHMIS.Product.Domain.UnitsOfMeasure;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Application.Results;

namespace YHMIS.Product.Application.UnitsOfMeasure.UseCases.Create;

public sealed class CreateHandler(IUnitOfMeasureRepository repository, IUnitOfWork uow) : Handler(uow)
{
    public async Task<OneOf<Success<int>, AlreadyExists, Shared.Results.Error>> Handle(CreateCommand command)
    {
        var operation = UnitOfMeasureOperations.Create(0, command.Name, command.Abbreviation);

        if(operation.HasError)
            return operation.Error.Value;
        
        var um = operation.Value!;

        if(await repository.NameExists(um.Name))
            return new AlreadyExists(um.Name, nameof(um.Name));
        if (um.Abbreviation is not null && await repository.AbbreviationExists(um.Abbreviation))
            return new AlreadyExists(um.Abbreviation, nameof(um.Abbreviation));
        

        
        var id = await repository.AddAsync(um);

        await SaveChangesAsync();
        return new Success<int>(id);
    }
}