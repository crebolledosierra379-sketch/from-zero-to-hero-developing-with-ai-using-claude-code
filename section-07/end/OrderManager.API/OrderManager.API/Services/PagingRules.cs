namespace OrderManager.API.Services;

/// <summary>
/// Paging bounds and the messages describing them. Shared so the controller's
/// 400 guard and the service's backstop throw assert the same literal.
/// </summary>
public static class PagingRules
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MinPageSize = 1;
    public const int MaxPageSize = 100;

    public const string InvalidPageMessage = "Page must be 1 or greater.";
    public const string InvalidPageSizeMessage = "Page size must be between 1 and 100.";
}
