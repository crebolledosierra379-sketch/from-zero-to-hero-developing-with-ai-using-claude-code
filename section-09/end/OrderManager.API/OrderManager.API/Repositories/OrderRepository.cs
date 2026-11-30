using Microsoft.EntityFrameworkCore;
using OrderManager.API.Data;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IOrderRepository
{
    /// <summary>Includes <c>Customer</c> and <c>Lines</c> (with <c>Product</c>) — same eager-loading
    /// shape as every other read method here, so callers never need a second fetch.</summary>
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

    private IQueryable<Order> OrdersWithDetails() =>
        _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Lines)
                .ThenInclude(l => l.Product);

    public Task<List<Order>> GetAllAsync() => OrdersWithDetails().ToListAsync();

    public Task<int> CountAsync() => _db.Orders.CountAsync();

    public Task<List<Order>> GetPagedAsync(int skip, int take) =>
        OrdersWithDetails()
            .OrderByDescending(o => o.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

    public Task<Order?> GetByIdAsync(int id) =>
        OrdersWithDetails().FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Order>> GetByCustomerIdAsync(int customerId) =>
        OrdersWithDetails()
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Order order) => await _db.Orders.AddAsync(order);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
