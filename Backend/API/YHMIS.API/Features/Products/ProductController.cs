using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneOf.Types;
using YHMIS.Product.Application.Products.UseCases.Create;
using YHMIS.Product.Application.Products.UseCases.GetByKey;

namespace YHMIS.API.Features.Products;

[ApiController]
[Route("Api/products")]
public sealed class ProductController
(
    CreateProductHandler create,
    GetProductByKeyHandler getProductByKey
)
 : Controller
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create(CreateCommand command,CancellationToken ct)
    {
        var result = await create.HandleAsync(command,ct);

        return result.Match<IActionResult>
        (
            success => Ok(success.Value),
            error => BadRequest(error.Message)
        );
    }

    [HttpGet("GetByKey")]
    public async Task<IActionResult> GetByKey(int id)
    {
        var result = await getProductByKey.GetProductByKeyAsync(id);

        return result.Match<IActionResult>
        (
            success => Ok(success.Value),
            notFound => NotFound($"Product With id {id} was not found"),
            error => BadRequest(error.Message)
        );
    }

}