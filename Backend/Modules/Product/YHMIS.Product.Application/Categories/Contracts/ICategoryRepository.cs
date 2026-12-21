using YHMIS.Product.Domain.Categories;
using YHMIS.Shared.Application.Abstractions;

namespace YHMIS.Product.Application.Categories.Contracts;

public interface ICategoryRepository : IRepository<int, Category>
{
    Task<int> AddAsync(Domain.Categories.Category category);
    Task<Domain.Categories.Category?> GetByIdAsync(int id); 
    Task<bool> Exists(string name);
    Task<bool> Exists(int id);
}