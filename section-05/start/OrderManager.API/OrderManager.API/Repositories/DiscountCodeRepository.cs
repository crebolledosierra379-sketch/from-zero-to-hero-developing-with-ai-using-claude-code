using Microsoft.EntityFrameworkCore;
using OrderManager.API.Data;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IDiscountCodeRepository
{
    /// <summary>Exact match: the caller is responsible for normalizing <paramref name="code"/> first.</summary>
    Task<DiscountCode?> GetByCodeAsync(string code);
}

public class DiscountCodeRepository : IDiscountCodeRepository
{
    private readonly OrderManagerDbContext _db;

    public DiscountCodeRepository(OrderManagerDbContext db)
    {
        _db = db;
    }

    public Task<DiscountCode?> GetByCodeAsync(string code) =>
        _db.DiscountCodes.AsNoTracking().FirstOrDefaultAsync(d => d.Code == code);
}
