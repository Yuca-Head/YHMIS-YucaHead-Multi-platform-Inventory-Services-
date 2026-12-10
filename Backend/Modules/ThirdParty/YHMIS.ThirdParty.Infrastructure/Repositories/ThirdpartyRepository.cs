using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Infrastructure.Persistence;
using YHMIS.Thirdparty.Infrastructure.Repositories;

namespace YHMIS.Thirdparty.Infrastructure.Repositories;

public sealed class ThirdpartyRepository(ThirdpartyDbContext context) : IThirdpartyRepository
{
    public async Task<Domain.Thirdparties.Thirdparty> AddAsync(Domain.Thirdparties.Thirdparty thirdparty)
    {
        await context.Thirdparty.AddAsync(thirdparty);
        await context.SaveChangesAsync();
        var tp = await context.Thirdparty.OrderBy(x => x.Key).LastAsync();

        return tp;
    }

    public async Task<bool> Exists(int id)
    => await context.Thirdparty.AnyAsync(x => x.Key == id);
}