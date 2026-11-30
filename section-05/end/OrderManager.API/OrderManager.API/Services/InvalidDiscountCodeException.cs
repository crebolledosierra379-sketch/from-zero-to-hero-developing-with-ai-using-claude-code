namespace OrderManager.API.Services;

/// <summary>
/// Thrown by <see cref="OrderService.CreateAsync"/> when a non-blank discount
/// code doesn't resolve to an active, unexpired <see cref="Entities.DiscountCode"/>.
/// </summary>
public class InvalidDiscountCodeException : Exception
{
    public InvalidDiscountCodeException() : base(DiscountRules.InvalidCodeMessage) { }
}
