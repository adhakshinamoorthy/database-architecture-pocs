using Microsoft.EntityFrameworkCore;
using OrderApi.Cosmos.Models;

namespace OrderApi.Cosmos.Data;

public class CosmosOrderDbContext(DbContextOptions<CosmosOrderDbContext> options)
    : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToContainer("orders");
            entity.HasKey(o => o.Id);

            // This is the most important line in this project: it tells Cosmos how to
            // physically distribute the container's data. Every Order document is routed
            // to a partition based on its CustomerId.
            entity.HasPartitionKey(o => o.CustomerId);

            // Same idea as the Mongo project: items are embedded, not a separate container.
            entity.OwnsMany(o => o.Items);
        });
    }
}
