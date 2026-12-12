
namespace YHMIS.Product.Application.Products.Contracts;

public interface IProductRepository
{
    Task<Domain.Products.Product> AddAsync(Domain.Products.Product product);
    Task<bool> ExistsAsync(string SKU);
}