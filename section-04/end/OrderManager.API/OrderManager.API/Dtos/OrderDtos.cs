namespace OrderManager.API.Dtos;

public record CreateOrderLineDto(int ProductId, int Quantity);

public record CreateOrderDto(int CustomerId, List<CreateOrderLineDto> Lines);

public record OrderLineDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record OrderDto(int Id, int CustomerId, string CustomerName, DateTime CreatedAt, List<OrderLineDto> Lines, decimal Total);

/// <summary>
/// A single page of results. <paramref name="TotalCount"/> is the number of items
/// across all pages, not the number in <paramref name="Items"/>.
/// </summary>
public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount);
