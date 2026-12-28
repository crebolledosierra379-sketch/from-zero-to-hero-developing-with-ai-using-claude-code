namespace OrderManager.API.Entities;

public class DiscountCode
{
    public const int CodeMaxLength = 50;

    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;

    /// <summary>Percentage off the subtotal, between 0 and 100 inclusive.</summary>
    public decimal Percentage { get; set; }

    public bool IsActive { get; set; }

    /// <summary>UTC instant after which the code stops working. Null means it never expires.</summary>
    public DateTime? ExpiresAt { get; set; }

    public bool IsAvailableAt(DateTime utcNow) =>
        IsActive && (ExpiresAt is null || ExpiresAt > utcNow);
}
