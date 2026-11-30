using Microsoft.EntityFrameworkCore;
using OrderManager.API.Data;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task AddAsync(Order order);
    Task SaveChangesAsync();
}

public class OrderRepository : IOrderRepository
{
    private readonly OrderManagerDbContext _db;

    public OrderRepository(OrderManagerDbContext db)
    {
        _db = db;
    }

    // NOTE: intentional N+1 — does not Include Customer or Lines.
    // Section 6 will fix this.
    public Task<List<Order>> GetAllAsync() => _db.Orders.ToListAsync();

    public Task<Order?> GetByIdAsync(int id) =>
        _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Lines)
                .ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task AddAsync(Order order) => await _db.Orders.AddAsync(order);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
