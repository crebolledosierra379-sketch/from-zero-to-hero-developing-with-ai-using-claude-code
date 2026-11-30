using Microsoft.EntityFrameworkCore;
using OrderManager.API.Data;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task<int> CountAsync();
    Task<List<Order>> GetPagedAsync(int skip, int take);
    Task<Order?> GetByIdAsync(int id);
    Task<List<Order>> GetByCustomerIdAsync(int customerId);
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

    public Task<int> CountAsync() => _db.Orders.CountAsync();

    public Task<List<Order>> GetPagedAsync(int skip, int take) =>
        _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Lines)
                .ThenInclude(l => l.Product)
            .OrderByDescending(o => o.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

    public Task<Order?> GetByIdAsync(int id) =>
        _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Lines)
                .ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Order>> GetByCustomerIdAsync(int customerId) =>
        _db.Orders
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.Customer)
            .Include(o => o.Lines)
                .ThenInclude(l => l.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Order order) => await _db.Orders.AddAsync(order);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
