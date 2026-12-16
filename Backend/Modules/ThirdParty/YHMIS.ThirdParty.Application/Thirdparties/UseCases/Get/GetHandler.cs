using OneOf;
using OneOf.Types;
using YHMIS.Shared.Application.Models;
using YHMIS.Shared.Application.Results;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;

namespace YHMIS.Thirdparty.Application.Thirdparties.UseCases.Get;

public sealed class GetHandler(IThirdpartyRepository repository)
{
    public async Task<OneOf<Success<ThirdpartyDto>, NotFound>> Handle(int id)
    {
        var entity = await repository.GetAsync(id);

        if(entity is null)
            return new NotFound();
        
        return new Success<ThirdpartyDto>(entity.ToDto());
    }
    
    
}