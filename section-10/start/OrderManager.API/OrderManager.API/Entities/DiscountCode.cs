namespace OrderManager.API.Entities;

public class DiscountCode
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public bool IsAvailableAt(DateTime utcNow) =>
        IsActive && (ExpiresAt is null || ExpiresAt > utcNow);
}
