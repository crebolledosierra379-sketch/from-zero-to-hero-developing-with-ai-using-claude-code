using Microsoft.EntityFrameworkCore;
using OrderManager.API.Data;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);
}

public class CustomerRepository : ICustomerRepository
{
    private readonly OrderManagerDbContext _db;

    public CustomerRepository(OrderManagerDbContext db)
    {
        _db = db;
    }

    public Task<Customer?> GetByIdAsync(int id) => _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
}
