using Microsoft.EntityFrameworkCore;
using OrderApi.Postgres.Models;

namespace OrderApi.Postgres.Data;

public class PostgresOrderDbContext(DbContextOptions<PostgresOrderDbContext> options)
    : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
            entity.HasKey(o => o.Id);

            // Store the enum as text ("Pending", "Shipped", ...) instead of an integer.
            // Easier to read directly in the database while learning.
            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(o => o.TotalAmount)
                .HasColumnType("numeric(18,2)");

            // Map the Dictionary<string,string> straight onto a jsonb column.
            entity.Property(o => o.Metadata)
                .HasColumnType("jsonb");

            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // A GIN index lets Postgres search *inside* the jsonb column efficiently,
            // instead of scanning every row and inspecting the JSON in application code.
            entity.HasIndex(o => o.Metadata).HasMethod("gin");

            entity.HasIndex(o => o.CustomerId);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.UnitPrice).HasColumnType("numeric(18,2)");
        });
    }
}
