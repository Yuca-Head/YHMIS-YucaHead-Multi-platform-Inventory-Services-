using YHMIS.Product.Application.Categories.Contracts;
using YHMIS.Product.Application.Categories.Dtos;
using YHMIS.Product.Application.Mappers;
using YHMIS.Shared.Application.Models;
using YHMIS.Shared.Application.Results;
using YHMIS.Shared.Application.Util;

namespace YHMIS.Product.Application.Categories.UseCases.GetPage;


public sealed class CategoryPaged (ICategoryRepository repository)
{
    public async Task<PagedResult<int, CategoryDto>> GetPage(PagedRequest<int?> request)
    => (await 
    (request.Cursor.HasValue ? 
    repository.GetPage(request.Cursor.Value, request.PageSize) :
    repository.GetPage(request.PageSize)
    ))
    .Map(x => x.ToDto());
}