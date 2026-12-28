namespace OrderManager.API.Services;

/// <summary>
/// Thrown when an order request fails a caller-correctable rule. Every message is written
/// for the client and is returned verbatim in a 400 ProblemDetails by the global exception
/// handler. Never put internal or unvalidated data in the message.
/// </summary>
public sealed class OrderValidationException : Exception
{
    public const string EmptyLinesMessage = "An order must contain at least one line.";
    public const string NonPositiveQuantityMessage = "Every order line must have a quantity greater than zero.";
    public const string UnknownDiscountMessage = "The discount code does not exist.";
    public const string InactiveDiscountMessage = "The discount code is not active.";
    public const string ExpiredDiscountMessage = "The discount code has expired.";

    public OrderValidationException(string message) : base(message) { }

    public static OrderValidationException CustomerNotFound(int customerId) =>
        new($"Customer {customerId} not found.");

    public static OrderValidationException ProductNotFound(int productId) =>
        new($"Product {productId} not found.");
}
