using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.Get;
using YHMIS.ThirdParty.Application.ThirdpartyRoles.UseCases.Supplier.AddProduct;
using YHMIS.ThirdParty.Application.ThirdpartyRoles.UseCases.Supplier.GetSupplierProductPage;



namespace YHMIS.API.Features.Thirdparty;


[ApiController]
[Authorize]
[Route("api/thirdparty")]
public sealed class ThirdpartyRoleController(AssignRoleHandler handler, GetHandler getHandler,
GetSupplierProductPageHandler getProducts, AddProductHandler addProduct) : ControllerBase
{   
    [HttpPost("{id}/customer/assign")]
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

    [HttpPost("{id}/supplier/assign")]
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
    

    [HttpGet("{supplierId:int}/supplier/products/{cursor:int}/page/{pageSize:int}")]
    public async Task<IActionResult> GetSupplierProducts(int supplierId, int cursor, int pageSize)
    {
        var result = await getProducts.Handle(supplierId, new(new(cursor, supplierId), pageSize));


        return result.Match<IActionResult>
        (
            success => Ok(success.Value),
            notFound => NotFound()
        );
    }

    [HttpPost("supplier/products/add")]
    public async Task<IActionResult> ProductToSupplier(AddProductCommand command)
    {
        var result = await addProduct.Handle(command);

        return result.Match<IActionResult>
        (
            success => NoContent(),
            sNotfound => NotFound("Supplier not found"),
            pNotfound => NotFound("Product not found"),
            notFound => NotFound()
        );
    }


}   