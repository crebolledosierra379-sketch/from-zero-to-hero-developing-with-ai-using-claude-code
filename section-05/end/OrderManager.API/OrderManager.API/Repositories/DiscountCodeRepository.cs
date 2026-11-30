using Microsoft.EntityFrameworkCore;
using OrderManager.API.Data;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IDiscountCodeRepository
{
    Task<DiscountCode?> GetByCodeAsync(string code);
}

public class DiscountCodeRepository : IDiscountCodeRepository
{
    private readonly OrderManagerDbContext _db;

    public DiscountCodeRepository(OrderManagerDbContext db)
    {
        _db = db;
    }

    // Exact match only — the caller (OrderService) normalizes (trim + uppercase)
    // before calling this, so no case-insensitive comparison happens here.
    public Task<DiscountCode?> GetByCodeAsync(string code) =>
        _db.DiscountCodes.FirstOrDefaultAsync(d => d.Code == code);
}
