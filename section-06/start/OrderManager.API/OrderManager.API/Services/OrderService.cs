using Microsoft.Extensions.Logging;
using OrderManager.API.Dtos;
using OrderManager.API.Entities;
using OrderManager.API.Repositories;

namespace OrderManager.API.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync();
    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when page or pageSize is out of range.</summary>
    Task<PagedResult<OrderDto>> GetPagedAsync(int page, int pageSize);
    Task<OrderDto?> GetByIdAsync(int id);
    /// <summary>Returns null when the customer does not exist.</summary>
    Task<List<OrderDto>?> GetByCustomerIdAsync(int customerId);
    Task<OrderDto> CreateAsync(CreateOrderDto request);
}

// NOTE: intentionally a "fat service" with mixed responsibilities
// (validation, mapping, logging, business logic). Section 6 will refactor it.
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;
    private readonly ICustomerRepository _customers;
    private readonly IDiscountCodeRepository _discountCodes;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orders,
        IProductRepository products,
        ICustomerRepository customers,
        IDiscountCodeRepository discountCodes,
        ILogger<OrderService> logger)
    {
        _orders = orders;
        _products = products;
        _customers = customers;
        _discountCodes = discountCodes;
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

    public async Task<PagedResult<OrderDto>> GetPagedAsync(int page, int pageSize)
    {
        if (page < PagingRules.DefaultPage)
        {
            throw new ArgumentOutOfRangeException(nameof(page), PagingRules.InvalidPageMessage);
        }

        if (pageSize < PagingRules.MinPageSize || pageSize > PagingRules.MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), PagingRules.InvalidPageSizeMessage);
        }

        var totalCount = await _orders.CountAsync();
        var orders = await _orders.GetPagedAsync((page - 1) * pageSize, pageSize);

        return new PagedResult<OrderDto>(orders.Select(Map).ToList(), page, pageSize, totalCount);
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        return order is null ? null : Map(order);
    }

    public async Task<List<OrderDto>?> GetByCustomerIdAsync(int customerId)
    {
        var customer = await _customers.GetByIdAsync(customerId);
        if (customer is null) return null;

        var orders = await _orders.GetByCustomerIdAsync(customerId);
        return orders.Select(Map).ToList();
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto request)
    {
        if (request.Lines is null || request.Lines.Count == 0)
        {
            throw new ArgumentException("An order must contain at least one line.", nameof(request));
        }

        _logger.LogInformation("Creating order for customer {CustomerId} with {LineCount} lines",
            request.CustomerId, request.Lines.Count);

        var customer = await _customers.GetByIdAsync(request.CustomerId)
            ?? throw new InvalidOperationException($"Customer {request.CustomerId} not found.");

        string? appliedDiscountCode = null;
        decimal discountPercentage = 0m;

        var normalizedDiscountCode = request.DiscountCode?.Trim().ToUpperInvariant();
        if (!string.IsNullOrEmpty(normalizedDiscountCode))
        {
            var discountCode = await _discountCodes.GetByCodeAsync(normalizedDiscountCode);
            if (discountCode is null || !discountCode.IsAvailableAt(DateTime.UtcNow))
            {
                throw new InvalidDiscountCodeException();
            }

            appliedDiscountCode = discountCode.Code;
            discountPercentage = discountCode.Percentage;
        }

        var order = new Order
        {
            CustomerId = customer.Id,
            CreatedAt = DateTime.UtcNow,
            AppliedDiscountCode = appliedDiscountCode,
            DiscountPercentage = discountPercentage,
            Lines = new List<OrderLine>()
        };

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
