
using YHMIS.Shared.Application.Abstractions;

namespace YHMIS.Product.Application.Products.Contracts;

public interface IProductRepository : IRepository<int, Domain.Products.Product>
{
    Task<int> AddAsync(Domain.Products.Product product);
    Task<bool> ExistsAsync(string SKU);

    Task<Domain.Products.Product?> GetByKeyAsync(int id);
}