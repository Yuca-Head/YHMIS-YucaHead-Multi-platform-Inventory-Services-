using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneOf.Types;
using YHMIS.Product.Application.Products.UseCases.Create;
using YHMIS.Product.Application.Products.UseCases.GetByKey;

namespace YHMIS.API.Features.Products;

[ApiController]
[Route("api/products")]
[Authorize]
public sealed class ProductController
(CreateProductHandler create, GetProductByKeyHandler getProductByKey): ControllerBase
{
    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCommand command, CancellationToken ct)
    {
        var result = await create.HandleAsync(command,ct);

        return result.Match<IActionResult>
        (
            success    => Ok(success.Value),
            cNotFound  => NotFound("Category not found"),
            umNotFound => NotFound("Unit of measure not found"),
            bNotFound  => NotFound("Brand not found"),
            error      => BadRequest(error.Message)
        );
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await getProductByKey.GetProductByKeyAsync(id);

        return result.Match<IActionResult>
        (
            success  => Ok(success.Value),
            notFound => NotFound(),
            error    => BadRequest(error.Message)
        );
    }

}