using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YHMIS.Product.Application.Categories.UseCases.Create;
using YHMIS.Product.Application.Categories.UseCases.GetByKey;
using YHMIS.Product.Application.Categories.UseCases.GetPage;

namespace YHMIS.API.Features.Products;

[ApiController]
[Route("api/category")]
[Authorize]
public sealed class CategoryController(CreateCategoryHandler create, GetCategoryByKeyHandler get, CategoryPaged getPages) : ControllerBase
{
    [HttpPost("create")]
    public async Task<IActionResult> Create(string name)
    {
        var result = await create.Handle(name);

        return result.Match<IActionResult>
        (
            success       => Ok(success.Value),
            alreadyExists => Conflict(alreadyExists.Value),
            error         => BadRequest(error)
        );
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    => (await get.Get(id)).Match<IActionResult>
    (
        success => Ok(success.Value),
        notFound => NotFound()
    );

    [HttpGet("page/{cursor:int}/{pageSize:int}")]
    public async Task<IActionResult> GetPage(int? cursor, int pageSize)
    => Ok(await getPages.GetPage(new(cursor, pageSize)));

}