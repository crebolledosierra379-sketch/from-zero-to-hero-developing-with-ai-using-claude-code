namespace OrderManager.API.Services;

/// <summary>
/// Thrown by <see cref="OrderService.CreateAsync"/> for every caller-correctable failure:
/// empty lines, non-positive quantities, unknown customers or products, and unknown,
/// inactive, or expired discount codes. <see cref="Exception.Message"/> is always safe to
/// surface to the caller as-is — see <see cref="ExceptionHandling.GlobalExceptionHandler"/>.
/// </summary>
public class OrderValidationException : Exception
{
    /// <param name="message">Shown to the caller verbatim in the 400 response — must not contain internal details.</param>
    public OrderValidationException(string message) : base(message) { }
}
