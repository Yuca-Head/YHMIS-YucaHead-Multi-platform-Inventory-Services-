using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YHMIS.Product.Application.UnitsOfMeasure.UseCases.Create;
using YHMIS.Product.Application.UnitsOfMeasure.UseCases.Get;

namespace YHMIS.API.Features.Products;

[ApiController]
[Route("api/unitOfMeasure")]
[Authorize]
public sealed class UnitOfmeasureController(GetUMHandler get, CreateHandler create) : ControllerBase
{

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCommand command)
    {
        var result = await create.Handle(command);

        return result.Match<IActionResult>
        (
            success       => Ok(success.Value),
            alreadyExists => Conflict($"{alreadyExists.Property} '{alreadyExists.Value}' already exists"),
            error         => BadRequest(error)
        );
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await get.Get(id);

        return result.Match<IActionResult>
        (
            success  => Ok(success.Value),
            notFound => NotFound()
        );
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    => Ok(await get.Get());
    
}

