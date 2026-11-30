using Microsoft.AspNetCore.Mvc;
using OrderManager.API.Controllers;
using OrderManager.API.Dtos;
using OrderManager.API.Services;

namespace OrderManager.API.Tests;

public class CustomersControllerTests
{
    // Returns whatever the test hands it, so the controller's null -> 404
    // translation can be exercised without a database.
    private sealed class StubOrderService : IOrderService
    {
        private readonly List<OrderDto>? _customerOrders;

        public StubOrderService(List<OrderDto>? customerOrders) => _customerOrders = customerOrders;

        public Task<List<OrderDto>?> GetByCustomerIdAsync(int customerId) =>
            Task.FromResult(_customerOrders);

        public Task<List<OrderDto>> GetAllAsync() => Task.FromResult(new List<OrderDto>());

        public Task<PagedResult<OrderDto>> GetPagedAsync(int page, int pageSize) =>
            Task.FromResult(new PagedResult<OrderDto>(new List<OrderDto>(), page, pageSize, 0));

        public Task<OrderDto?> GetByIdAsync(int id) => Task.FromResult<OrderDto?>(null);

        public Task<OrderDto> CreateAsync(CreateOrderDto request) =>
            throw new NotSupportedException();
    }

    private static OrderDto Order(int id, DateTime createdAt) =>
        new(id, 1, "Acme", createdAt, new List<OrderLineDto>(), 0m, null, 0m, 0m);

    [Fact]
    public async Task GetOrders_UnknownCustomer_ReturnsNotFound()
    {
        var controller = new CustomersController(new StubOrderService(null));

        var result = await controller.GetOrders(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetOrders_KnownCustomer_ReturnsOrdersInServiceOrder()
    {
        var orders = new List<OrderDto>
        {
            Order(2, new DateTime(2026, 3, 3, 0, 0, 0, DateTimeKind.Utc)),
            Order(1, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc))
        };
        var controller = new CustomersController(new StubOrderService(orders));

        var result = await controller.GetOrders(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<List<OrderDto>>(ok.Value);
        Assert.Equal(new[] { 2, 1 }, returned.Select(o => o.Id));
    }
}
