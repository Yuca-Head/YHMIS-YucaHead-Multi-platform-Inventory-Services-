using System.IO.Compression;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.ThirdpartyRoles.Contracts;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Roles.CustomerRole;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole;

namespace YHMIS.Thirdparty.Infrastructure.Repositories;

public sealed class ThirdpartyRoleRepository(YhmisDbContext context) : IThirdpartyRoleRepository
{

    public async Task AssignAsASupplier(SupplierRole role)
    {
        context.Roles.Attach(role.Role);
        await context.Suppliers.AddAsync(role);
    }

    public async Task AssignAsACustomer(CustomerRole role)
    {
        context.Roles.Attach(role.Role);
        await context.Customers.AddAsync(role);
    }

    public Task<bool> ExistsAsync(int thirdPartyId)
    => context.Roles.AnyAsync(x => x.Key == thirdPartyId);

    public async Task<int> AssignRole(ThirdpartyRole role)
    {
        context.Roles.Attach(role);
        await context.Roles.AddAsync(role);

        return await NextId();
    }

    private async Task<int> NextId()
    => (await context.Roles.Select(x => x.Key).Order().LastOrDefaultAsync()) + 1;

    public async Task<bool> HasCustomerRole(int thirdPartyId)
    => await context.Customers.AnyAsync(x => x.Key == thirdPartyId);

    public async Task<bool> HasSupplierRole(int thirdPartyId)
    => await context.Suppliers.AnyAsync(x => x.Key == thirdPartyId);

    public async Task<CustomerRole?> GetCustomerAsync(int thirdPartyId)
    => await context.Customers.FirstOrDefaultAsync(x => x.Key == thirdPartyId);

    public async Task<SupplierRole?> GetSupplierAsync(int thirdPartyId)
    => await context.Suppliers.FirstOrDefaultAsync(x => x.Key == thirdPartyId);

    public async Task<ThirdpartyRole?> GetAsync(int thirdPartyId)
    => await context.Roles.FirstOrDefaultAsync(x => x.Key == thirdPartyId);
}