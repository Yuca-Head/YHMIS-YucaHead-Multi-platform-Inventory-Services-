using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.Get;

namespace YHMIS.API.Features.Thirdparty;


[ApiController]
[Authorize]
[Route("api/thirdparty")]
public sealed class ThirdpartyRoleController(AssignRoleHandler handler, GetHandler getHandler) : Controller
{   
    [HttpPost("{id}/roles/customer/assign")]
    public async Task<IActionResult> AssignCustomerRole(int id)
    {
        var result = await handler.HandleForCustomer(new(id, null));

        return result.Match<IActionResult>
        (
            success => NoContent(),
            notFound => NotFound(),
            alreadyExists => BadRequest("Third-party already has customer role"),
            error => BadRequest(error.Message)
        );
    }

    [HttpPost("{id}/roles/supplier/assign")]
    public async Task<IActionResult> AssignSupplierRole(int id)
    {
        var result = await handler.HandleForSupplier(new(id, null));

        return result.Match<IActionResult>
        (
            success => NoContent(),
            notFound => NotFound(),
            alreadyExists => BadRequest("Third-party already has supplier role"),
            error => BadRequest(error.Message)
        );
    }

    [HttpGet("{id:int}/customer")]
    public async Task<IActionResult> GetCustomer(int id)
    {
        var result = await getHandler.GetCustomer(id);

        return result.Match<IActionResult>(
            success => Ok(success.Value),
            notFound => NotFound()
        );
    }

    [HttpGet("{id:int}/supplier")]
    public async Task<IActionResult> GetSupplier(int id)
    {
        var result = await getHandler.GetSupplier(id);

        return result.Match<IActionResult>(
            success => Ok(success.Value),
            notFound => NotFound()
        );
    }




}