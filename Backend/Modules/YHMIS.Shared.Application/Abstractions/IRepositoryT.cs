using System.Linq.Expressions;
using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Application.Results;

namespace YHMIS.Shared.Application.Abstractions;

/// <summary>
/// Generic repository.
/// </summary>
/// <typeparam name="TKey">Type of the entity key used for retrieval and pagination.</typeparam>
/// <typeparam name="TEntity">Entity type.</typeparam>
public interface IRepository<TKey, TEntity> : IRepository
where TEntity : class, IEntity<TKey>
{
    /// <summary>
    /// Retrieves a page of entities using cursor-based pagination.
    /// </summary>
    /// <param name="pageSize">Maximum number of entities to retrieve.</param>
    /// <returns>
    /// A page containing the retrieved entities, the next cursor, and
    /// an indicator of whether more entities are available.
    /// </returns>
    Task<PagedResult<TKey, TEntity>> GetPage(int pageSize, Expression<Func<TEntity, bool>>? predicate = null);

    /// <summary>
    /// Retrieves a page of entities starting after the specified cursor.
    /// </summary>
    /// <param name="cursor">Cursor identifying the last entity of the previous page.</param>
    /// <param name="pageSize">Maximum number of entities to retrieve.</param>
    /// <returns>
    /// A page containing the retrieved entities, the next cursor, and
    /// an indicator of whether more entities are available.
    /// </returns>
    Task<PagedResult<TKey, TEntity>> GetPage(TKey cursor, int pageSize, Expression<Func<TEntity, bool>>? predicate = null);

    /// <summary>
    /// Gets an entity by it primary key (or key selected).
    /// </summary>
    /// <param name="key">Entity key</param>
    /// <returns>Entity if found.</returns>
    Task<TEntity?> GetAsync(TKey key);

    Task<IEnumerable<TEntity>> Where(Expression<Func<TEntity, bool>> predicate);
}