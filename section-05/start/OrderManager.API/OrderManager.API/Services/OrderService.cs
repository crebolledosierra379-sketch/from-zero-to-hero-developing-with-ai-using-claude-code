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
            throw new OrderValidationException(OrderValidationException.EmptyLinesMessage);
        }

        if (request.Lines.Any(l => l.Quantity <= 0))
        {
            throw new OrderValidationException(OrderValidationException.NonPositiveQuantityMessage);
        }

        _logger.LogInformation("Creating order for customer {CustomerId} with {LineCount} lines",
            request.CustomerId, request.Lines.Count);

        var customer = await _customers.GetByIdAsync(request.CustomerId)
            ?? throw OrderValidationException.CustomerNotFound(request.CustomerId);

        var now = DateTime.UtcNow;
        var discount = await ResolveDiscountAsync(request.DiscountCode, now);

        var order = new Order
        {
            CustomerId = customer.Id,
            CreatedAt = now,
            Lines = new List<OrderLine>(),
            AppliedDiscountCode = discount?.Code,
            DiscountPercentage = discount?.Percentage ?? 0m
        };

        // BUG: OrderLine.UnitPrice is never set, so totals come out as 0.
        foreach (var lineRequest in request.Lines)
        {
            var product = await _products.GetByIdAsync(lineRequest.ProductId)
                ?? throw OrderValidationException.ProductNotFound(lineRequest.ProductId);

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

    /// <summary>Returns null when no code was supplied; throws <see cref="OrderValidationException"/> when it can't be applied.</summary>
    private async Task<DiscountCode?> ResolveDiscountAsync(string? rawCode, DateTime utcNow)
    {
        var code = rawCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code)) return null;

        var discount = await _discountCodes.GetByCodeAsync(code)
            ?? throw new OrderValidationException(OrderValidationException.UnknownDiscountMessage);

        if (!discount.IsActive)
            throw new OrderValidationException(OrderValidationException.InactiveDiscountMessage);

        if (!discount.IsAvailableAt(utcNow))
            throw new OrderValidationException(OrderValidationException.ExpiredDiscountMessage);

        // A stored percentage outside 0-100 is corrupt data, not a caller mistake: surface it as a 500.
        if (discount.Percentage < 0m || discount.Percentage > 100m)
            throw new InvalidOperationException(
                $"Discount code {discount.Code} has an invalid percentage ({discount.Percentage}).");

        return discount;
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
        var discountAmount = Math.Round(
            subtotal * order.DiscountPercentage / 100m, 2, MidpointRounding.AwayFromZero);

        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.Customer?.Name ?? string.Empty,
            order.CreatedAt,
            lines,
            subtotal,
            order.AppliedDiscountCode,
            order.DiscountPercentage,
            subtotal - discountAmount
        );
    }
}
