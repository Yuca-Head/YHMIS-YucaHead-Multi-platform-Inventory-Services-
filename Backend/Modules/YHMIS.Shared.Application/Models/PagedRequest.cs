using System.Linq.Expressions;

namespace YHMIS.Shared.Application.Models;

public readonly record struct PagedRequest<TKey, TEntity>
(TKey? Cursor, int PageSize);