using System.IO.Compression;
using Microsoft.EntityFrameworkCore;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;
using YHMIS.Thirdparty.Infrastructure.Persistence;

namespace YHMIS.Thirdparty.Infrastructure.Repositories;

public sealed class ThirdpartyRoleRepository(ThirdpartyDbContext context) : IThirdpartyRoleRepository
{

    public async Task<Error?> AssignAsASupplier(int thirdPartyId, string? code)
    {
        if(await context.Suppliers.AnyAsync(x => x.Key == thirdPartyId))
            return new Error("ThirdPartyRole.SupplierRole.AlreadyAssigned", "This third-party already has supplier role");

        var tp = await context.Roles.FindAsync(thirdPartyId);

        if(tp is null)
        {
            var result = await CreateRole(thirdPartyId, code);
            
            if(result.HasError)
                return result.Error;
            
            tp = result.Value;
        }

        var supplierResult = SupplierRoleOperations.Create(tp);

        if(supplierResult.HasError)
            return supplierResult.Error;

        await context.Suppliers.AddAsync(supplierResult.Value);

        await context.SaveChangesAsync();

        return null;
    }

    public async Task<Error?> AssingAsACustomer(int thirdPartyId, string? code)
    {
        if(await context.Customers.AnyAsync(x => x.Key == thirdPartyId))
            return new Error("ThirdPartyRole.CustomerRole.AlreadyAssigned", "This third-party already has customer role");

        var tp = await context.Roles.FindAsync(thirdPartyId);

        if(tp is null)
        {
            var result = await CreateRole(thirdPartyId, code);
            
            
            if(result.HasError)
                return result.Error;
            
            tp = result.Value;
        }

        var customerResult = CustomerRoleOperations.Create(tp);
    

        if(customerResult.HasError)
            return customerResult.Error;

        await context.Customers.AddAsync(customerResult.Value);

        await context.SaveChangesAsync();

        return null;
    }   

    private async Task<Result<ThirdpartyRole>> CreateRole(int thirdPartyId, string? code)
    {
        var tpResult = ThirdpartyRoleOperations.Create(thirdPartyId, code);   

        if (tpResult.Error.HasValue)
            return Result<ThirdpartyRole>.Failure(tpResult.Error.Value);

        await context.Roles.AddAsync(tpResult.Value);

        await context.SaveChangesAsync();

        var tp = await context.Roles
            .Where(p => p.Key == thirdPartyId)
            .FirstAsync();   

        return Result<ThirdpartyRole>.Success(tp);
    }
}