using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.PostgreSQL.Persistence;
using YHMIS.Product.Application.Brands.Contracts;
using YHMIS.Product.Domain.Brands;

namespace YHMIS.Product.Infrastructure.Repositories;

public sealed class BrandRepository(YhmisDbContext context) : IBrandRepository
{
    public async Task<Brand> AddAsync(Brand brand)
    {
        await context.Brands.AddAsync(brand);
        return await context.Brands.LastAsync();
    }

    //get by primary key
    public async Task<Brand?> GetByIdAsync(int id)
    => await context.Brands.FindAsync(id);
}