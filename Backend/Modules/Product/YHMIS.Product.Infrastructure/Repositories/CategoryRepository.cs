

using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Abstractions;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.Categories.Contracts;
using YHMIS.Product.Domain.Categories;
using YHMIS.Shared.Application.Util;

namespace YHMIS.Product.Infrastructure.Repositories;

public sealed class CategoryRepository(YhmisDbContext context) : 
Repository<int, Category, YhmisDbContext>(new(context.Categories, context)), 
ICategoryRepository
{
    public async Task<int> AddAsync(Category category)
    {
        await Context.Categories.AddAsync(category);
        return await GetNextId();
    }

    public Task<bool> Exists(int id)
    => Context.Categories.AnyAsync(x => x.Key == id);

    public Task<bool> Exists(string name)
    => Context.Categories.AnyAsync(x => x.Name.ToLower() == name.ToLower());

    public async Task<Category?> GetByIdAsync(int id)
    => await Context.Categories.FindAsync(id);

    public async Task<int> GetNextId()
    => await Context.Categories.AnyAsync() ? (await Context.Categories.Order().Select(x => x.Key).LastAsync()) + 1 :
    1;
}