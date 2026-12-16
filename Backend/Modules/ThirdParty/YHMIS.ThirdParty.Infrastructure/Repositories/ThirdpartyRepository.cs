using System.Data.Common;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Abstractions;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Thirdparty.Application.Mappers;
using YHMIS.Thirdparty.Application.Thirdparties.Contracts;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;


namespace YHMIS.Thirdparty.Infrastructure.Repositories;

public sealed class ThirdpartyRepository(YhmisDbContext context) : 
Repository<int, Domain.Thirdparties.Thirdparty, YhmisDbContext> (new(context.Thirdparty, context)), IThirdpartyRepository
{
    protected override YhmisDbContext Context { get => base.Context; init => base.Context = value; }
    public async Task<int> AddAsync(Domain.Thirdparties.Thirdparty thirdparty)
    {
        await Context.Thirdparty.AddAsync(thirdparty);
        return await GetNextId();
    }

    public async Task<bool> ExistsAsync(int id)
    => await Context.Thirdparty.AnyAsync(x => x.Key == id);


    public Task<Domain.Thirdparties.Thirdparty?> GetLastAsync()
    => Context.Thirdparty.OrderBy(x => x.Key).LastOrDefaultAsync();

    private async Task<int> GetNextId()
    => (await Context.Thirdparty.Select(x => x.Key).Order().LastOrDefaultAsync())+1;
    
    public async Task<IEnumerable<ThirdpartyWithRoles>> GetWithRolesAsync
    (IEnumerable<int> thirdpartyIds)
    {
        if(!thirdpartyIds.Any())
            return [];


        var entities = await Context.Thirdparty
        .AsNoTracking()
        .Where(x => thirdpartyIds.Contains(x.Key))
        .LeftJoin(Context.Customers, tp => tp.Key, cr => cr.Key, 
        (tp, cr) => new {tp, cr})
        .LeftJoin(Context.Suppliers, tpcr => tpcr.tp.Key, sr => sr.Key, (tpcr, sr)
        => new {tpcr.tp, tpcr.cr, sr}).ToListAsync();

        return entities.Select(x => new ThirdpartyWithRoles(x.tp.ToDto(), x.cr?.ToDto(), x.sr?.ToDto()));
    }

}