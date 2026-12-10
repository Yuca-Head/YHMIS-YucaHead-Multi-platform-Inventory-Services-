using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YHMIS.Thirdparty.Application.Thirdparties.UseCases.Create;

namespace YHMIS.API.Features.Thirdparty;


[ApiController]
[Authorize]
[Route("api/thirdparty")]
public sealed class ThirdpartyController(CreateHandler createHandler) : Controller
{
    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCommand request)
    {
        var result = await createHandler.Handle(request);

        return result.Match<IActionResult>
        (
            success => Ok(success.Value),
            error => BadRequest(error.Message)
        );
    }
}