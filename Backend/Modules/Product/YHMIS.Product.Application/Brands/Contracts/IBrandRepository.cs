using YHMIS.Product.Domain.Brands;
using YHMIS.Shared.Application.Abstractions;

namespace YHMIS.Product.Application.Brands.Contracts;

public interface IBrandRepository : IRepository
{
    Task<int> AddAsync(Brand brand);
    Task<Brand?> GetByIdAsync(int id);
    Task<bool> Exists(int id);
    Task<bool> Exists(string name);
    Task<Brand> GetDefault();
    IAsyncEnumerable<Brand> GetEveryting();
}