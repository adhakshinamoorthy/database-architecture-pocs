using Microsoft.EntityFrameworkCore;
using OrderApi.MySql.Models;

namespace OrderApi.MySql.Data;

public class MySqlOrderDbContext(DbContextOptions<MySqlOrderDbContext> options)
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

            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            entity.Property(o => o.Notes)
                .HasColumnType("text");

            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(o => o.CustomerId);

            // The FULLTEXT index on Notes is deliberately NOT declared here. EF Core's
            // fluent API has no first-class concept of a MySQL FULLTEXT index, so it is
            // created with raw SQL instead - see Data/FullTextSearch.cs and Program.cs.
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)");
        });
    }
}
