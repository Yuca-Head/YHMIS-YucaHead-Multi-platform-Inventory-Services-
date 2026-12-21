using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Abstractions;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.Products.Contracts;

namespace YHMIS.Product.Infrastructure.Repositories;

public sealed class ProductRepository(YhmisDbContext context) : 
Repository<int, Domain.Products.Product, YhmisDbContext>(new(context.Products, context)), IProductRepository
{
    public async Task<int> AddAsync(Domain.Products.Product product)
    {
        //this entity is tracked until makes save changes
        await context.Products.AddAsync(product);

    
        return await GetNextId();
    }

    public Task<bool> ExistsAsync(string SKU)
    => context.Products.AnyAsync(x => x.SKU == SKU);

    private async Task<int> GetNextId()
    => await Context.Products.AnyAsync()?
    (await Context.Products.Select(x => x.Key).Order().LastOrDefaultAsync())+1 
    : 1;

    public async Task<Domain.Products.Product?> GetByKeyAsync(int id)
    => await context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.UnitOfMeasure) //includeS the whole table
            .FirstOrDefaultAsync(p => p.Key == id);
    
}