

using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.UnitsOfMeasure.Contracts;
using YHMIS.Product.Domain.UnitsOfMeasure;

namespace YHMIS.Product.Infrastructure.Repositories;
public sealed class UnitOfMeasureRepository(YhmisDbContext context) : IUnitOfMeasureRepository
{
    public Task<bool> AbbreviationExists(string abb)
    => context.UnitsOfMeasure.AnyAsync(x => x.Abbreviation == abb);

    public async Task<int> AddAsync(UnitOfMeasure unitOfMeasure)
    {
        await context.UnitsOfMeasure.AddAsync(unitOfMeasure);
        return await GetNextId();
    }

    public Task<bool> Exists(int id)
    => context.UnitsOfMeasure.AnyAsync(x => x.Key == id);

    public async Task<UnitOfMeasure?> GetByIdAsync(int id)
    => await context.UnitsOfMeasure.FindAsync(id);

    public Task<UnitOfMeasure> GetDefault()
    => context.UnitsOfMeasure.FirstAsync(x => x.Key == 0);

    public async IAsyncEnumerable<UnitOfMeasure> GetEverythingAsync()
    {
        await foreach(var um in context.UnitsOfMeasure)
            yield return um;
    }

    public Task<bool> NameExists(string name)
    => context.UnitsOfMeasure.AnyAsync(x => x.Name.ToLower() == name.ToLower());

    private async Task<int> GetNextId()
    => await context.UnitsOfMeasure.AnyAsync() ? (await context.UnitsOfMeasure.Select(x => x.Key).Order().LastOrDefaultAsync())+1
    : 1;
}