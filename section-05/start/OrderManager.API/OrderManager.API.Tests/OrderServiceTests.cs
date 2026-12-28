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
        new(new OrderRepository(db), new ProductRepository(db), new CustomerRepository(db), new DiscountCodeRepository(db), NullLogger<OrderService>.Instance);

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
    public async Task CreateAsync_WithEmptyLines_ThrowsAndPersistsNothing()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.CreateAsync(new CreateOrderDto(1, new List<CreateOrderLineDto>())));

        Assert.Equal(OrderValidationException.EmptyLinesMessage, ex.Message);
        Assert.Empty(db.Orders);
    }

    [Fact]
    public async Task CreateAsync_WithPositiveQuantity_PersistsTheLineQuantity()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var dto = await service.CreateAsync(new CreateOrderDto(1, new List<CreateOrderLineDto>
        {
            new(1, 1),
            new(2, 7)
        }));

        Assert.Equal(new[] { 1, 7 }, dto.Lines.Select(l => l.Quantity));
        var stored = db.OrderLines.Where(l => l.OrderId == dto.Id).OrderBy(l => l.ProductId).ToList();
        Assert.Equal(new[] { 1, 7 }, stored.Select(l => l.Quantity));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateAsync_WithNonPositiveQuantity_ThrowsAndPersistsNothing(int quantity)
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.CreateAsync(new CreateOrderDto(1, new List<CreateOrderLineDto> { new(1, 2), new(2, quantity) })));

        Assert.Equal(OrderValidationException.NonPositiveQuantityMessage, ex.Message);
        Assert.Empty(db.Orders);
    }

    [Fact]
    public async Task CreateAsync_UnknownCustomer_ThrowsValidationExceptionAndPersistsNothing()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.CreateAsync(new CreateOrderDto(999, new List<CreateOrderLineDto> { new(1, 1) })));

        Assert.Equal("Customer 999 not found.", ex.Message);
        Assert.Empty(db.Orders);
    }

    [Fact]
    public async Task CreateAsync_UnknownProduct_ThrowsValidationExceptionAndPersistsNothing()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.CreateAsync(new CreateOrderDto(1, new List<CreateOrderLineDto> { new(999, 1) })));

        Assert.Equal("Product 999 not found.", ex.Message);
        Assert.Empty(db.Orders);
    }

    private static CreateOrderDto OrderWithCode(string? code) =>
        new(1, new List<CreateOrderLineDto> { new(1, 1) }, code);

    [Fact]
    public async Task CreateAsync_WithPaddedLowercaseDiscountCode_NormalizesAndStoresSnapshot()
    {
        using var db = CreateDb();
        db.DiscountCodes.Add(new DiscountCode { Id = 1, Code = "SAVE10", Percentage = 10m, IsActive = true });
        db.SaveChanges();
        var service = CreateService(db);

        var dto = await service.CreateAsync(OrderWithCode("  save10 "));

        Assert.Equal("SAVE10", dto.AppliedDiscountCode);
        Assert.Equal(10m, dto.DiscountPercentage);
        var stored = db.Orders.Single(o => o.Id == dto.Id);
        Assert.Equal("SAVE10", stored.AppliedDiscountCode);
        Assert.Equal(10m, stored.DiscountPercentage);
    }

    [Fact]
    public async Task CreateAsync_WithoutDiscountCode_StoresNoDiscountSnapshot()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var dto = await service.CreateAsync(OrderWithCode(null));

        Assert.Null(dto.AppliedDiscountCode);
        Assert.Equal(0m, dto.DiscountPercentage);
        var stored = db.Orders.Single(o => o.Id == dto.Id);
        Assert.Null(stored.AppliedDiscountCode);
        Assert.Equal(0m, stored.DiscountPercentage);
    }

    [Fact]
    public async Task CreateAsync_UnknownDiscountCode_ThrowsAndPersistsNothing()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.CreateAsync(OrderWithCode("NOPE")));

        Assert.Equal(OrderValidationException.UnknownDiscountMessage, ex.Message);
        Assert.Empty(db.Orders);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(150)]
    public async Task CreateAsync_DiscountWithCorruptPercentage_ThrowsUnexpectedErrorAndPersistsNothing(int percentage)
    {
        using var db = CreateDb();
        db.DiscountCodes.Add(new DiscountCode { Id = 1, Code = "BROKEN", Percentage = percentage, IsActive = true });
        db.SaveChanges();
        var service = CreateService(db);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(OrderWithCode("BROKEN")));

        Assert.Empty(db.Orders);
    }

    [Fact]
    public async Task CreateAsync_InactiveDiscountCode_ThrowsAndPersistsNothing()
    {
        using var db = CreateDb();
        db.DiscountCodes.Add(new DiscountCode { Id = 1, Code = "PAUSED30", Percentage = 30m, IsActive = false });
        db.SaveChanges();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.CreateAsync(OrderWithCode("PAUSED30")));

        Assert.Equal(OrderValidationException.InactiveDiscountMessage, ex.Message);
        Assert.Empty(db.Orders);
    }

    [Fact]
    public async Task CreateAsync_ExpiredDiscountCode_ThrowsAndPersistsNothing()
    {
        using var db = CreateDb();
        db.DiscountCodes.Add(new DiscountCode
        {
            Id = 1,
            Code = "EXPIRED50",
            Percentage = 50m,
            IsActive = true,
            ExpiresAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
        db.SaveChanges();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.CreateAsync(OrderWithCode("EXPIRED50")));

        Assert.Equal(OrderValidationException.ExpiredDiscountMessage, ex.Message);
        Assert.Empty(db.Orders);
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
    public async Task GetByCustomerIdAsync_UnknownCustomer_ReturnsNull()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var result = await service.GetByCustomerIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByCustomerIdAsync_KnownCustomer_ReturnsOnlyTheirOrdersNewestFirst()
    {
        using var db = CreateDb();
        db.Customers.Add(new Customer { Id = 2, Name = "Globex", Email = "g@g.test" });
        db.Orders.Add(new Order
        {
            Id = 10,
            CustomerId = 1,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Lines = { new OrderLine { ProductId = 1, Quantity = 2, UnitPrice = 10m } }
        });
        db.Orders.Add(new Order
        {
            Id = 11,
            CustomerId = 2,
            CreatedAt = new DateTime(2026, 2, 2, 0, 0, 0, DateTimeKind.Utc),
            Lines = { new OrderLine { ProductId = 2, Quantity = 1, UnitPrice = 25m } }
        });
        db.Orders.Add(new Order
        {
            Id = 12,
            CustomerId = 1,
            CreatedAt = new DateTime(2026, 3, 3, 0, 0, 0, DateTimeKind.Utc),
            Lines = { new OrderLine { ProductId = 2, Quantity = 3, UnitPrice = 25m } }
        });
        db.SaveChanges();
        var service = CreateService(db);

        var result = await service.GetByCustomerIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(new[] { 12, 10 }, result!.Select(o => o.Id));
        // Customer and Product navigations must be loaded for mapping to fill these in.
        Assert.All(result, o => Assert.Equal("Acme", o.CustomerName));
        Assert.Equal("Gadget", result[0].Lines.Single().ProductName);
        Assert.Equal(75m, result[0].Total);
    }

    [Fact]
    public async Task GetByCustomerIdAsync_CustomerWithNoOrders_ReturnsEmptyList()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var result = await service.GetByCustomerIdAsync(1);

        Assert.NotNull(result);
        Assert.Empty(result!);
    }

    // CreateAsync stamps CreatedAt from UtcNow, so ordering-sensitive tests seed
    // Order rows directly with explicit UTC values.
    private static void SeedThreeOrders(OrderManagerDbContext db)
    {
        db.Orders.Add(new Order
        {
            Id = 10,
            CustomerId = 1,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Lines = { new OrderLine { ProductId = 1, Quantity = 2, UnitPrice = 10m } }
        });
        db.Orders.Add(new Order
        {
            Id = 11,
            CustomerId = 1,
            CreatedAt = new DateTime(2026, 2, 2, 0, 0, 0, DateTimeKind.Utc),
            Lines = { new OrderLine { ProductId = 2, Quantity = 1, UnitPrice = 25m } }
        });
        db.Orders.Add(new Order
        {
            Id = 12,
            CustomerId = 1,
            CreatedAt = new DateTime(2026, 3, 3, 0, 0, 0, DateTimeKind.Utc),
            Lines = { new OrderLine { ProductId = 2, Quantity = 3, UnitPrice = 25m } }
        });
        db.SaveChanges();
    }

    [Fact]
    public async Task GetPagedAsync_FirstPage_ReturnsNewestFirstWithTotalCount()
    {
        using var db = CreateDb();
        SeedThreeOrders(db);
        var service = CreateService(db);

        var result = await service.GetPagedAsync(1, 2);

        Assert.Equal(new[] { 12, 11 }, result.Items.Select(o => o.Id));
        Assert.Equal(1, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(3, result.TotalCount);
        // Customer and Product navigations must be loaded for mapping to fill these in.
        Assert.All(result.Items, o => Assert.Equal("Acme", o.CustomerName));
        Assert.Equal("Gadget", result.Items[0].Lines.Single().ProductName);
        Assert.Equal(75m, result.Items[0].Total);
    }

    [Fact]
    public async Task GetPagedAsync_SecondPage_ReturnsRemainingItemsWithTotalCount()
    {
        using var db = CreateDb();
        SeedThreeOrders(db);
        var service = CreateService(db);

        var result = await service.GetPagedAsync(2, 2);

        Assert.Equal(new[] { 10 }, result.Items.Select(o => o.Id));
        Assert.Equal(2, result.Page);
        Assert.Equal(3, result.TotalCount);
    }

    [Fact]
    public async Task GetPagedAsync_PageBeyondEnd_ReturnsEmptyItemsWithTotalCount()
    {
        using var db = CreateDb();
        SeedThreeOrders(db);
        var service = CreateService(db);

        var result = await service.GetPagedAsync(99, 20);

        Assert.Empty(result.Items);
        Assert.Equal(3, result.TotalCount);
    }

    [Fact]
    public async Task GetPagedAsync_WhenEmpty_ReturnsEmptyItemsAndZeroTotalCount()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var result = await service.GetPagedAsync(1, 20);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetPagedAsync_WithInvalidPage_Throws(int page)
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.GetPagedAsync(page, 20));

        Assert.StartsWith(PagingRules.InvalidPageMessage, ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task GetPagedAsync_WithInvalidPageSize_Throws(int pageSize)
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var ex = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.GetPagedAsync(1, pageSize));

        Assert.StartsWith(PagingRules.InvalidPageSizeMessage, ex.Message);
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
