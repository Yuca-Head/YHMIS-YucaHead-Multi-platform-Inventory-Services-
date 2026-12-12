using YHMIS.Product.Application.Products.Contracts;

namespace YHMIS.Product.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    public async Task<Product.Domain.Products.Product> AddAsync(Product.Domain.Products.Product product)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsAsync(string SKU)
    {
        throw new NotImplementedException();
    }
}