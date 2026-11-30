namespace OrderManager.API.Dtos;

public record CreateOrderLineDto(int ProductId, int Quantity);

public record CreateOrderDto(int CustomerId, List<CreateOrderLineDto> Lines);

public record OrderLineDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record OrderDto(int Id, int CustomerId, string CustomerName, DateTime CreatedAt, List<OrderLineDto> Lines, decimal Total);
