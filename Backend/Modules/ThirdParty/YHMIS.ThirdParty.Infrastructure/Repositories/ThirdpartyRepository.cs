using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Infrastructure.Repositories;

namespace YHMIS.Thirdparty.Infrastructure.Repositories;

public sealed class ThirdpartyRepository(YhmisDbContext context) : IThirdpartyRepository
{
    public async Task<int> AddAsync(Domain.Thirdparties.Thirdparty thirdparty)
    {
        await context.Thirdparty.AddAsync(thirdparty);

        return await GetNextId();
    }

    public async Task<bool> ExistsAsync(int id)
    => await context.Thirdparty.AnyAsync(x => x.Key == id);

    public Task<Domain.Thirdparties.Thirdparty?> GetLastAsync()
    => context.Thirdparty.OrderBy(x => x.Key).LastOrDefaultAsync();

    private async Task<int> GetNextId()
    => (await context.Thirdparty.Select(x => x.Key).Order().LastOrDefaultAsync())+1;
    

}