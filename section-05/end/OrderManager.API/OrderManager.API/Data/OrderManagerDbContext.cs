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
    public DbSet<DiscountCode> DiscountCodes => Set<DiscountCode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(p => p.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<OrderLine>().Property(l => l.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Order>().Property(o => o.DiscountPercentage).HasPrecision(5, 2);

        modelBuilder.Entity<DiscountCode>(b =>
        {
            b.Property(d => d.Code)
                .HasMaxLength(50)
                .IsRequired();
            b.HasIndex(d => d.Code)
                .IsUnique();
            b.Property(d => d.Percentage)
                .HasPrecision(5, 2);
            b.ToTable(t => t.HasCheckConstraint(
                "CK_DiscountCodes_Percentage_Range",
                "Percentage >= 0 AND Percentage <= 100"));
        });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Acme Corp", Email = "orders@acme.test" },
            new Customer { Id = 2, Name = "Globex", Email = "purchasing@globex.test" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Widget", UnitPrice = 9.99m, StockQuantity = 100 },
            new Product { Id = 2, Name = "Gadget", UnitPrice = 19.99m, StockQuantity = 50 },
            new Product { Id = 3, Name = "Gizmo", UnitPrice = 29.99m, StockQuantity = 25 }
        );

        modelBuilder.Entity<DiscountCode>().HasData(
            new DiscountCode { Id = 1, Code = "SAVE10", Percentage = 10m, IsActive = true, ExpiresAt = null },
            new DiscountCode { Id = 2, Code = "SAVE20", Percentage = 20m, IsActive = true, ExpiresAt = null },
            new DiscountCode { Id = 3, Code = "PAUSED30", Percentage = 30m, IsActive = false, ExpiresAt = null },
            new DiscountCode
            {
                Id = 4,
                Code = "EXPIRED50",
                Percentage = 50m,
                IsActive = true,
                ExpiresAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
