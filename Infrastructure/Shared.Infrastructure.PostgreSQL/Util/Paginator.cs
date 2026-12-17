using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Models;
using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Application.Results;

namespace Shared.Infrastructure.PostgreSQL.Util;

public class Paginator<TKey, TEntity> where TEntity : class, IEntity<TKey>
{

    public Paginator(DbSet<TEntity> dbSet, Expression<Func<TEntity, TKey>> keySelector, 
    Func<TKey, Expression<Func<TEntity, bool>>>? cursorPredicate = null)
    {
        _keyAccessor = keySelector.Compile();
        _keySelector = keySelector;
        _dbSet = dbSet;

        CursorPredicate = cursorPredicate ?? BuildCursorPredicate;
    }
    private readonly Expression<Func<TEntity, TKey>> _keySelector;
    private readonly Func<TEntity, TKey> _keyAccessor;
    public Expression<Func<TEntity, TKey>>? SecondKeySelector {get; init;} = null;
    private readonly DbSet<TEntity> _dbSet;


    /// <summary>
    /// Creates the expression used to retrieve entities whose keys
    /// come after the specified cursor.
    /// </summary>
    public Func<TKey, Expression<Func<TEntity, bool>>> CursorPredicate {get;}

    public Task<PagedResult<TKey, TEntity>> GetPage(int pageSize, Expression<Func<TEntity, bool>>? predicate = null)
    => GetPageInternal(default!, pageSize, false, predicate);
    

    public Task<PagedResult<TKey, TEntity>> GetPage(TKey cursor, int pageSize, Expression<Func<TEntity, bool>>? predicate = null)
    => GetPageInternal(cursor, pageSize, true, predicate);
    

    private async Task<PagedResult<TKey, TEntity>> GetPageInternal
    (TKey cursor, int pageSize, bool hasCursor, Expression<Func<TEntity, bool>>? predicate)
    {
        if (pageSize <= 0 || pageSize == int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (hasCursor)
            query = query.Where(CursorPredicate(cursor));
        if (predicate is not null)
            query = query.Where(predicate);

        var items = SecondKeySelector is null ? await query
            .OrderBy(_keySelector)
            .Take(pageSize + 1)
            .ToListAsync() 
            :
            await query
            .OrderBy(_keySelector)
            .ThenBy(SecondKeySelector)
            .Take(pageSize + 1)
            .ToListAsync() ;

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