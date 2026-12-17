using System.Linq.Expressions;

namespace YHMIS.Shared.Application.Models;

public readonly record struct PagedRequest<TKey>
(TKey? Cursor, int PageSize);