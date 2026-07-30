using Microsoft.EntityFrameworkCore;
using OrderApi.Mssql.Models;

namespace OrderApi.Mssql.Data;

public class MssqlOrderDbContext(DbContextOptions<MssqlOrderDbContext> options)
    : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(o => o.CustomerId);

            // Turn "orders" into a SQL Server SYSTEM-VERSIONED TEMPORAL TABLE.
            // ValidFrom/ValidTo are the period columns SQL Server uses to track when each
            // row-version was "current". OrdersHistory is where SQL Server automatically
            // stores every previous version whenever a row is updated or deleted.
            entity.ToTable("orders", tb => tb.IsTemporal(temporal =>
            {
                temporal.HasPeriodStart("ValidFrom");
                temporal.HasPeriodEnd("ValidTo");
                temporal.UseHistoryTable("OrdersHistory");
            }));
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)");
        });
    }
}
