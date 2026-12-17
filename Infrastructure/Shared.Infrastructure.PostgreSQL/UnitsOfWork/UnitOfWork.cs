using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Application.Abstractions;

namespace Shared.Infrastructure.PostgreSQL.UnitsOfWork;

public sealed class UnitOfWork(YhmisDbContext context) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    => context.SaveChangesAsync(cancellationToken);
    
}