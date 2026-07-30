using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using OrderApi.Mongo.Models;

namespace OrderApi.Mongo.Data;

public class MongoOrderDbContext(DbContextOptions<MongoOrderDbContext> options)
    : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToCollection("orders");

            // OwnsMany tells EF Core "store Items as a nested array inside the parent
            // document" instead of "store Items in their own collection with a foreign key."
            // This is the natural way to model a one-to-many relationship in MongoDB.
            entity.OwnsMany(o => o.Items);
        });
    }
}
