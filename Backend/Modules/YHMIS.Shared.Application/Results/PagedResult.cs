namespace YHMIS.Shared.Application.Results;
/// <summary>
/// Represents a page of entities retrieved through cursor-based pagination.
/// </summary>
/// <typeparam name="TKey">Type of the cursor key.</typeparam>
/// <typeparam name="TEntity">Type of the entities.</typeparam>
/// <param name="Items">Entities included in the current page.</param>
/// <param name="NextCursor">Cursor to retrieve the next page, or null when unavailable.</param>
/// <param name="PageSize">Maximum number of entities requested.</param>
/// <param name="HasMore">Indicates whether additional entities are available.</param>
public record PagedResult<TKey, TEntity>(IReadOnlyList<TEntity> Items, TKey? NextCursor,
int PageSize, bool HasMore);