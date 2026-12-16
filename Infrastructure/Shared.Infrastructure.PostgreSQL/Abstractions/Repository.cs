using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Models;
using Shared.Infrastructure.PostgreSQL.Persistence;
using Shared.Infrastructure.PostgreSQL.Util;
using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Application.Results;

namespace Shared.Infrastructure.PostgreSQL.Abstractions;

public abstract class Repository<TKey, TEntity, TDbContext>(RepositoryParameters<TKey, TEntity, TDbContext> parameters)
: IRepository<TKey, TEntity>
where TEntity : class, IEntity<TKey> where TDbContext : DbContext
{
    protected DbSet<TEntity> DbSet { get; init; } = parameters.DbSet;
    protected virtual TDbContext Context { get; init; } = parameters.Context;

    protected Paginator<TKey, TEntity> Paginator { get; init; } = new(parameters.DbSet, x => x.Key);

    public virtual async Task<TEntity?> GetAsync(TKey key)
    {
        if(key is null)
            return null;
        
        return await DbSet.FirstOrDefaultAsync(x => key.Equals(x.Key));
    }

    public Task<PagedResult<TKey, TEntity>> GetPage(int pageSize, Expression<Func<TEntity, bool>>? predicate = null)
    => Paginator.GetPage(pageSize, predicate);

    public Task<PagedResult<TKey, TEntity>> GetPage(TKey cursor, int pageSize, Expression<Func<TEntity, bool>>? predicate = null)
    => Paginator.GetPage(cursor, pageSize, predicate);

    public async Task<IEnumerable<TEntity>> Where(Expression<Func<TEntity, bool>> predicate)
    => DbSet.Where(predicate);
}
