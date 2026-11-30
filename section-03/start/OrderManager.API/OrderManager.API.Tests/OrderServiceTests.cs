using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManager.API.Data;
using OrderManager.API.Dtos;
using OrderManager.API.Entities;
using OrderManager.API.Repositories;
using OrderManager.API.Services;

namespace OrderManager.API.Tests;

public class OrderServiceTests
{
    private static OrderManagerDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<OrderManagerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new OrderManagerDbContext(options);
        db.Customers.Add(new Customer { Id = 1, Name = "Acme", Email = "a@a.test" });
        db.Products.Add(new Product { Id = 1, Name = "Widget", UnitPrice = 10m, StockQuantity = 100 });
        db.Products.Add(new Product { Id = 2, Name = "Gadget", UnitPrice = 25m, StockQuantity = 50 });
        db.SaveChanges();
        return db;
    }

    private static OrderService CreateService(OrderManagerDbContext db) =>
        new(new OrderRepository(db), new ProductRepository(db), new CustomerRepository(db), NullLogger<OrderService>.Instance);

    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsOrderWithId()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var dto = await service.CreateAsync(new CreateOrderDto(1, new List<CreateOrderLineDto>
        {
            new(1, 2)
        }));

        Assert.True(dto.Id > 0);
        Assert.Equal(1, dto.CustomerId);
        Assert.Single(dto.Lines);
    }

    [Fact]
    public async Task CreateAsync_UnknownCustomer_Throws()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateOrderDto(999, new List<CreateOrderLineDto> { new(1, 1) })));
    }

    [Fact]
    public async Task CreateAsync_UnknownProduct_Throws()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateOrderDto(1, new List<CreateOrderLineDto> { new(999, 1) })));
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var result = await service.GetByIdAsync(12345);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var result = await service.GetAllAsync();

        Assert.Empty(result);
    }
}
