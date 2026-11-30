using Microsoft.EntityFrameworkCore;
using OrderManager.API.Data;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetAllAsync();
}

public class ProductRepository : IProductRepository
{
    private readonly OrderManagerDbContext _db;

    public ProductRepository(OrderManagerDbContext db)
    {
        _db = db;
    }

    public Task<Product?> GetByIdAsync(int id) => _db.Products.FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Product>> GetAllAsync() => _db.Products.ToListAsync();
}
