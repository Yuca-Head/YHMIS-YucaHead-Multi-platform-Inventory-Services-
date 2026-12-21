using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Domain.Brands;

namespace YHMIS.Product.Infrastructure.Repositories;

public sealed class BrandRepository(YhmisDbContext context) : IBrandRepository
{
    public async Task<int> AddAsync(Brand brand)
    {
        await context.Brands.AddAsync(brand);
        return await GetNextId();
    }

    public Task<bool> Exists(int id)
    => context.Brands.AnyAsync(x => x.Key == id);

    public Task<bool> Exists(string name)
    => context.Brands.AnyAsync(x => x.Name.ToLower() == name.ToLower());

    //get by primary key
    public async Task<Brand?> GetByIdAsync(int id)
    => await context.Brands.FindAsync(id);

    public Task<Brand> GetDefault()
    => context.Brands.FirstAsync(x => x.Key == 0);

    public async IAsyncEnumerable<Brand> GetEveryting()
    {
        await foreach (var brand in context.Brands)
            yield return brand;
    }

    private async Task<int> GetNextId()
    => await context.Brands.AnyAsync() ? (await context.Brands.Select(x => x.Key).Order().LastOrDefaultAsync())+1 :
    1;
}