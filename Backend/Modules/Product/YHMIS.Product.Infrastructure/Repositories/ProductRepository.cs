using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.Products.Contracts;

namespace YHMIS.Product.Infrastructure.Repositories;

public sealed class ProductRepository(YhmisDbContext context) : IProductRepository
{
    public async Task<Product.Domain.Products.Product> AddAsync(Product.Domain.Products.Product product)
    {
         //this entity is tracked until makes save changes
        await context.AddAsync(product);

       
        return product;
    }
 
    public async Task<bool> ExistsAsync(string SKU)
    => await context.Products.AnyAsync(x => x.SKU == SKU);

    public async Task<Domain.Products.Product> GetLastAsync()
    => await context.Products.OrderBy(x => x.Key).LastAsync();

    public async Task<Domain.Products.Product?> GetByKeyAsync(int id)
    => await context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Include(p => p.UnitOfMeasure) //include the whole table
                    .FirstOrDefaultAsync(p => p.Key == id);
    
}