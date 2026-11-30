using OrderManager.API.Dtos;
using OrderManager.API.Entities;

namespace OrderManager.API.Services;

internal static class OrderMapper
{
    internal static OrderDto Map(Order order)
    {
        var lines = order.Lines.Select(l => new OrderLineDto(
            l.ProductId,
            l.Product?.Name ?? string.Empty,
            l.Quantity,
            l.UnitPrice,
            l.UnitPrice * l.Quantity
        )).ToList();

        var subtotal = lines.Sum(l => l.LineTotal);
        var total = subtotal - subtotal * (order.DiscountPercentage / 100m);

        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.Customer?.Name ?? string.Empty,
            order.CreatedAt,
            lines,
            subtotal,
            order.AppliedDiscountCode,
            order.DiscountPercentage,
            total
        );
    }
}
