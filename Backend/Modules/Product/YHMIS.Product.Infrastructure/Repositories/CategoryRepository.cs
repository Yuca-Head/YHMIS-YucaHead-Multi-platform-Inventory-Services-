

using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.Categories.Contrats;
using YHMIS.Product.Domain.Categories;

namespace YHMIS.Product.Infrastructure.Repositories;

public sealed class CategoryRepository(YhmisDbContext context) : ICategoryRepository
{
    public async Task<Category> AddAsync(Category category)
    {
        await context.Categories.AddAsync(category);
        return await context.Categories.OrderBy( x => x.Key).LastAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    => await context.Categories.FindAsync(id);
}