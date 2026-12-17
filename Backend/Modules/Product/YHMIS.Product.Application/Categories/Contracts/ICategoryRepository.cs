namespace YHMIS.Product.Application.Categories.Contrats;

public interface ICategoryRepository
{
    Task<Domain.Categories.Category> AddAsync(Domain.Categories.Category category);
    Task<Domain.Categories.Category?> GetByIdAsync(int id); 
}