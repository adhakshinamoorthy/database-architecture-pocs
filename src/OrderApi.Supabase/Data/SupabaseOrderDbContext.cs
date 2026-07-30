using Microsoft.EntityFrameworkCore;
using OrderApi.Supabase.Models;

namespace OrderApi.Supabase.Data;

public class SupabaseOrderDbContext(DbContextOptions<SupabaseOrderDbContext> options)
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
                .HasColumnType("numeric(18,2)");

            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(o => o.CustomerId);

            // Row Level Security itself is NOT declared here - EF Core's fluent API has no
            // concept of RLS. It is applied separately with raw SQL; see
            // Data/RowLevelSecurity.cs and Program.cs. Column names here (customer_id,
            // total_amount, ...) come from the UseSnakeCaseNamingConvention() call in
            // Program.cs, not from anything in this class.
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.UnitPrice).HasColumnType("numeric(18,2)");
        });
    }
}
