using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Shared.Abstractions;

namespace Shared.Infrastructure.PostgreSQL.UnitsOfWork;

public sealed class UnitOfWork(YhmisDbContext context) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    => context.SaveChangesAsync(cancellationToken);
    
}