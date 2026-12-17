

using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.UnitOfMeasure.Contracts;
using YHMIS.Product.Domain.UnitsOfMeasure;

namespace YHMIS.Product.Infrastructure.Repositories;
public sealed class UnitOfMeasureRepository(YhmisDbContext context) : IUnitOfMeasureRepository
{
    public async Task<UnitOfMeasure> AddAsync(UnitOfMeasure unitOfMeasure)
    {
        await context.UnitsOfMeasure.AddAsync(unitOfMeasure);
        return await context.UnitsOfMeasure.OrderBy(x => x.Key).LastAsync();
    }

    public async Task<UnitOfMeasure?> GetByIdAsync(int id)
    => await context.UnitsOfMeasure.FindAsync(id);

}