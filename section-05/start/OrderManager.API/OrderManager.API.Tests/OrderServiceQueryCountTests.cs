using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManager.API.Data;
using OrderManager.API.Entities;
using OrderManager.API.Repositories;
using OrderManager.API.Services;

namespace OrderManager.API.Tests;

// SQLite (not the in-memory provider) so Include/Skip/Take really translate to SQL
// and the command count reflects what a real request would send.
public class OrderServiceQueryCountTests
{
    private sealed class CommandRecorder : DbCommandInterceptor
    {
        public List<string> Commands { get; } = new();

        public void Reset() => Commands.Clear();

        private void Record(DbCommand command) => Commands.Add(command.CommandText);

        public override InterceptionResult<DbDataReader> ReaderExecuting(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            Record(command);
            return result;
        }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            Record(command);
            return new ValueTask<InterceptionResult<DbDataReader>>(result);
        }

        public override InterceptionResult<object> ScalarExecuting(
            DbCommand command, CommandEventData eventData, InterceptionResult<object> result)
        {
            Record(command);
            return result;
        }

        public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<object> result,
            CancellationToken cancellationToken = default)
        {
            Record(command);
            return new ValueTask<InterceptionResult<object>>(result);
        }

        public override InterceptionResult<int> NonQueryExecuting(
            DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
        {
            Record(command);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            Record(command);
            return new ValueTask<InterceptionResult<int>>(result);
        }
    }

    [Fact]
    public async Task GetPagedAsync_FiveOrders_ExecutesExactlyTwoCommands_CountAndPage()
    {
        // The in-memory SQLite database lives only as long as this connection stays open.
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var recorder = new CommandRecorder();
        var options = new DbContextOptionsBuilder<OrderManagerDbContext>()
            .UseSqlite(connection)
            .AddInterceptors(recorder)
            .Options;

        using var db = new OrderManagerDbContext(options);
        db.Database.EnsureCreated(); // HasData seeds customers 1-2 and products 1-3

        // Seed rows directly with explicit dates (CreateAsync would stamp UtcNow).
        for (var i = 0; i < 5; i++)
        {
            db.Orders.Add(new Order
            {
                CustomerId = 1 + i % 2,
                CreatedAt = new DateTime(2025, 1, 1 + i, 0, 0, 0, DateTimeKind.Utc),
                Lines =
                {
                    new OrderLine { ProductId = 1, Quantity = 1 + i, UnitPrice = 9.99m },
                    new OrderLine { ProductId = 2, Quantity = 1, UnitPrice = 19.99m }
                }
            });
        }
        db.SaveChanges();

        // Drop tracked entities so the service must load everything from the database,
        // instead of relying on relationship fixup from the seeding context.
        db.ChangeTracker.Clear();
        recorder.Reset();

        var service = new OrderService(
            new OrderRepository(db), new ProductRepository(db), new CustomerRepository(db),
            new DiscountCodeRepository(db), NullLogger<OrderService>.Instance);

        var result = await service.GetPagedAsync(1, 20);

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(5, result.Items.Count);
        Assert.All(result.Items, o =>
        {
            Assert.False(string.IsNullOrEmpty(o.CustomerName));
            Assert.Equal(2, o.Lines.Count);
            Assert.All(o.Lines, l => Assert.False(string.IsNullOrEmpty(l.ProductName)));
        });

        Assert.Equal(2, recorder.Commands.Count);
        Assert.Contains("COUNT(", recorder.Commands[0], StringComparison.OrdinalIgnoreCase);
        Assert.Contains("JOIN", recorder.Commands[1], StringComparison.OrdinalIgnoreCase);
    }
}
