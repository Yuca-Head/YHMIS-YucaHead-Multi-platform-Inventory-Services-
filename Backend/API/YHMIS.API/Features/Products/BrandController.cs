using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YHMIS.Product.Application.Brands.UseCases.Create;
using YHMIS.Product.Application.Brands.UseCases.Get;
using YHMIS.Product.Application.Brands.UseCases.GetByKey;

namespace YHMIS.API.Features.Products;


[ApiController]
[Route("api/brand")]
[Authorize]
public sealed class BrandController(GetBrandByKeyHandler gotya, GetBrands getBrands, CreateHandler create) : ControllerBase 
{

    [HttpPost("create")]
    public async Task<IActionResult> Create(string name)
    {
        var result = await create.Handle(name);

        return result.Match<IActionResult>
        (
            success       => Ok(success.Value),
            alreadyExists => Conflict(),
            error         => BadRequest(error)
        );
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await gotya.Get(id);

        return result.Match<IActionResult>
        (
            success => Ok(success.Value),
            notFound => NotFound()
        );
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    => Ok(await getBrands.Get().ToListAsync());
    
}