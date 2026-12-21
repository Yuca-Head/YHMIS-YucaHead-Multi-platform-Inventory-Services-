using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YHMIS.Thirdparty.Application.Thirdparties.UseCases.Create;

using YHMIS.Thirdparty.Application.Thirdparties.UseCases.Get;
using YHMIS.Shared.Application.Results;
using Microsoft.OpenApi;
using YHMIS.Thirdparty.Application.Thirdparties.UseCases.GetWithRoles;
using YHMIS.Shared.Application.Models;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;

namespace YHMIS.API.Features.Thirdparty;


[ApiController]
[Authorize]
[Route("api/thirdparty")]
public sealed class ThirdpartyController
(CreateHandler createHandler, GetHandler getHandler, GetWithRolesHandler getWithRolesHandler) : ControllerBase
{
    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCommand request)
    {
        var result = await createHandler.Handle(request);

        return result.Match<IActionResult>
        (
            success       => Ok(success.Value),
            alreadyExists => Conflict("code already exists"),
            error         => BadRequest(error.Message)
        );
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await getHandler.Handle(id);

        return result.Match<IActionResult>(
            success  => Ok(success.Value),
            notFound => NotFound()
        );
    }

    [HttpGet("{id:int}/withRoles")]
    public async Task<IActionResult> GetWithRoles(int id)
    {
        var result = await getWithRolesHandler.Hadle(id);

        return result.Match<IActionResult>(
            success  => Ok(success.Value),
            notFound => NotFound()
        );
    }

    [HttpGet("page/{cursor:int?}/{pageSize:int}")]
    public async Task<IActionResult> GetPage(int? cursor, int pageSize)
    => Ok(await getHandler.GetPageAsync(new(cursor, pageSize)));

    [HttpGet("withRoles/{cursor:int?}/{pageSize:int}")]
    public async Task<IActionResult> GetWithRolesPage(int? cursor, int pageSize)
    => Ok(await getWithRolesHandler.GetPage(new(cursor, pageSize)));
}