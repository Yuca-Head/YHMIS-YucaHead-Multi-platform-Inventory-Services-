using YHMIS.Shared.Application.Results;

namespace YHMIS.Shared.Application.Util;

public static class PagedResultExtensions
{
    public static PagedResult<TKey, TMapped> Map<TKey, TEntity, TMapped>
    (this PagedResult<TKey, TEntity> value, Func<TEntity, TMapped> converter, Func<TMapped, bool>? where = null)
    {
        var items = where is null ? value.Items.Select(converter) : value.Items.Select(converter).Where(where);

        return new([..items], value.NextCursor, value.PageSize, value.HasMore);
    }
    
    public static PagedResult<TKey, TMapped> Map<TKey, TEntity, TMapped>
    (this PagedResult<TKey, TEntity> value, IEnumerable<TMapped> newItems)
    => new([..newItems], value.NextCursor, value.PageSize, value.HasMore);
    
}