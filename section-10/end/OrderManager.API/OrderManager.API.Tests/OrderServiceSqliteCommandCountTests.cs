using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManager.API.Data;
using OrderManager.API.Entities;
using OrderManager.API.Repositories;
using OrderManager.API.Services;

namespace OrderManager.API.Tests;

// Uses a real SQLite connection (not the InMemory provider) because only a relational
// provider issues real ADO.NET commands for a DbCommandInterceptor to count. This is what
// proves Include/N+1 behavior instead of just relationship fixup papering over it.
public class OrderServiceSqliteCommandCountTests
{
    private static (OrderManagerDbContext Db, SqliteConnection Connection, CommandCountingInterceptor Interceptor) CreateSqliteDb()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var interceptor = new CommandCountingInterceptor();
        var options = new DbContextOptionsBuilder<OrderManagerDbContext>()
            .UseSqlite(connection)
            .AddInterceptors(interceptor)
            .Options;

        var db = new OrderManagerDbContext(options);
        db.Database.EnsureCreated();

        return (db, connection, interceptor);
    }

    private static void SeedFiveOrders(OrderManagerDbContext db)
    {
        for (var i = 0; i < 5; i++)
        {
            db.Orders.Add(new Order
            {
                CustomerId = 1,
                CreatedAt = new DateTime(2026, 1, i + 1, 0, 0, 0, DateTimeKind.Utc),
                Lines = { new OrderLine { ProductId = 1, Quantity = 1, UnitPrice = 9.99m } }
            });
        }

        db.SaveChanges();
    }

    private static OrderService CreateService(OrderManagerDbContext db) =>
        new(new OrderRepository(db), new ProductRepository(db), new CustomerRepository(db),
            new DiscountCodeRepository(db), NullLogger<OrderService>.Instance);

    [Fact]
    public async Task GetPagedAsync_FiveSeededOrders_ExecutesExactlyTwoCommands()
    {
        var (db, connection, interceptor) = CreateSqliteDb();
        using (connection)
        using (db)
        {
            SeedFiveOrders(db);
            var service = CreateService(db);
            interceptor.Reset();

            var result = await service.GetPagedAsync(1, 20);

            Assert.Equal(2, interceptor.Count);
            Assert.Equal(5, result.Items.Count);
            Assert.Equal(5, result.TotalCount);
        }
    }

    [Fact]
    public async Task GetAllAsync_FiveSeededOrders_ExecutesExactlyOneCommand()
    {
        var (db, connection, interceptor) = CreateSqliteDb();
        using (connection)
        using (db)
        {
            SeedFiveOrders(db);
            var service = CreateService(db);
            interceptor.Reset();

            var result = await service.GetAllAsync();

            Assert.Equal(1, interceptor.Count);
            Assert.Equal(5, result.Count);
        }
    }
}
