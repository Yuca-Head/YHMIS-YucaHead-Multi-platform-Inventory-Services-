using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Models;
using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Application.Results;

namespace Shared.Infrastructure.PostgreSQL.Util;

public sealed class Paginator<TKey, TEntity>(DbSet<TEntity> dbSet,
Expression<Func<TEntity, TKey>> keySelector) where TEntity : class, IEntity<TKey>
{
    private readonly Expression<Func<TEntity, TKey>> _keySelector = keySelector;
    private readonly Func<TEntity, TKey> _keyAccessor = keySelector.Compile();
    private readonly DbSet<TEntity> DbSet = dbSet;

    public Task<PagedResult<TKey, TEntity>> GetPage(int pageSize, Expression<Func<TEntity, bool>>? predicate = null)
    => GetPageInternal(default!, pageSize, false, predicate);
    

    public Task<PagedResult<TKey, TEntity>> GetPage(TKey cursor, int pageSize, Expression<Func<TEntity, bool>>? predicate = null)
    => GetPageInternal(cursor, pageSize, true, predicate);
    

    private async Task<PagedResult<TKey, TEntity>> GetPageInternal
    (TKey cursor, int pageSize, bool hasCursor, Expression<Func<TEntity, bool>>? predicate)
    {
        if (pageSize <= 0 || pageSize == int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        IQueryable<TEntity> query = DbSet.AsNoTracking();

        if (hasCursor)
            query = query.Where(BuildCursorPredicate(cursor));
        if (predicate is not null)
            query = query.Where(predicate);

        var items = await query
            .OrderBy(_keySelector)
            .Take(pageSize + 1)
            .ToListAsync();

        var hasMore = items.Count > pageSize;

        if (hasMore)
            items.RemoveAt(items.Count - 1);

        TKey? nextCursor = hasMore
            ? _keyAccessor(items[^1])
            : default;  

        return new PagedResult<TKey, TEntity>(
            items,
            nextCursor,
            pageSize,
            hasMore);
    }

    
    /// <summary>
    /// Creates the expression used to retrieve entities whose keys
    /// come after the specified cursor.
    /// </summary>
    /// <param name="cursor">Cursor used as the comparison reference.</param>
    /// <returns>A predicate that filters entities after the cursor.</returns>
    /// <remarks>
    /// Override this method when the key type requires a custom comparison,
    /// such as Guid. Default comparison only works on numbers
    /// </remarks>
    private Expression<Func<TEntity, bool>> BuildCursorPredicate(
        TKey cursor)
    {
        var parameter = _keySelector.Parameters[0];

        var comparison = Expression.GreaterThan(
            _keySelector.Body,
            Expression.Constant(cursor, typeof(TKey)));

        return Expression.Lambda<Func<TEntity, bool>>(
            comparison,
            parameter);
    }


}