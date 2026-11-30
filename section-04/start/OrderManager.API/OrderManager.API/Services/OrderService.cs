using Microsoft.Extensions.Logging;
using OrderManager.API.Dtos;
using OrderManager.API.Entities;
using OrderManager.API.Repositories;

namespace OrderManager.API.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync();
    Task<OrderDto?> GetByIdAsync(int id);
    Task<OrderDto> CreateAsync(CreateOrderDto request);
}

// NOTE: intentionally a "fat service" with mixed responsibilities
// (validation, mapping, logging, business logic). Section 6 will refactor it.
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;
    private readonly ICustomerRepository _customers;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orders,
        IProductRepository products,
        ICustomerRepository customers,
        ILogger<OrderService> logger)
    {
        _orders = orders;
        _products = products;
        _customers = customers;
        _logger = logger;
    }

    public async Task<List<OrderDto>> GetAllAsync()
    {
        var orders = await _orders.GetAllAsync();
        var result = new List<OrderDto>();

        foreach (var order in orders)
        {
            // N+1: re-fetching by id to get customer + lines.
            var full = await _orders.GetByIdAsync(order.Id);
            if (full is null) continue;
            result.Add(Map(full));
        }

        return result;
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        return order is null ? null : Map(order);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto request)
    {
        _logger.LogInformation("Creating order for customer {CustomerId} with {LineCount} lines",
            request.CustomerId, request.Lines.Count);

        var customer = await _customers.GetByIdAsync(request.CustomerId)
            ?? throw new InvalidOperationException($"Customer {request.CustomerId} not found.");

        var order = new Order
        {
            CustomerId = customer.Id,
            CreatedAt = DateTime.UtcNow,
            Lines = new List<OrderLine>()
        };

        // BUG: no validation that request.Lines is non-empty.
        // BUG: OrderLine.UnitPrice is never set, so totals come out as 0.
        foreach (var lineRequest in request.Lines)
        {
            var product = await _products.GetByIdAsync(lineRequest.ProductId)
                ?? throw new InvalidOperationException($"Product {lineRequest.ProductId} not found.");

            order.Lines.Add(new OrderLine
            {
                ProductId = product.Id,
                Quantity = lineRequest.Quantity
            });
        }

        await _orders.AddAsync(order);
        await _orders.SaveChangesAsync();

        var saved = await _orders.GetByIdAsync(order.Id)
            ?? throw new InvalidOperationException("Failed to reload created order.");

        return Map(saved);
    }

    private static OrderDto Map(Order order)
    {
        var lines = order.Lines.Select(l => new OrderLineDto(
            l.ProductId,
            l.Product?.Name ?? string.Empty,
            l.Quantity,
            l.UnitPrice,
            l.UnitPrice * l.Quantity
        )).ToList();

        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.Customer?.Name ?? string.Empty,
            order.CreatedAt,
            lines,
            lines.Sum(l => l.LineTotal)
        );
    }
}
