namespace YHMIS.Product.Application.Brands.Contracts;

public interface IBrandRepository
{
    Task<Domain.Brands.Brand> AddAsync(Domain.Brands.Brand brand);
    Task<Domain.Brands.Brand?> GetByIdAsync(int id);
}