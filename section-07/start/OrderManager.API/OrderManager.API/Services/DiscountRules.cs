namespace OrderManager.API.Services;

/// <summary>
/// The message for an unknown, inactive, or expired discount code. Shared so
/// the controller's 400 response and the service's throw assert the same literal.
/// </summary>
public static class DiscountRules
{
    public const string InvalidCodeMessage = "The discount code is invalid, inactive, or expired.";
}
