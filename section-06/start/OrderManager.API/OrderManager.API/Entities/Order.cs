namespace OrderManager.API.Entities;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderLine> Lines { get; set; } = new();
    public string? AppliedDiscountCode { get; set; }
    public decimal DiscountPercentage { get; set; }
}
