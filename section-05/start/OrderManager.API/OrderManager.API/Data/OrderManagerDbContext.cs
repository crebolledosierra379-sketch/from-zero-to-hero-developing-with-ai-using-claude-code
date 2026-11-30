using Microsoft.EntityFrameworkCore;
using OrderManager.API.Entities;

namespace OrderManager.API.Data;

public class OrderManagerDbContext : DbContext
{
    public OrderManagerDbContext(DbContextOptions<OrderManagerDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(p => p.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<OrderLine>().Property(l => l.UnitPrice).HasPrecision(18, 2);

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Acme Corp", Email = "orders@acme.test" },
            new Customer { Id = 2, Name = "Globex", Email = "purchasing@globex.test" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Widget", UnitPrice = 9.99m, StockQuantity = 100 },
            new Product { Id = 2, Name = "Gadget", UnitPrice = 19.99m, StockQuantity = 50 },
            new Product { Id = 3, Name = "Gizmo", UnitPrice = 29.99m, StockQuantity = 25 }
        );
    }
}
