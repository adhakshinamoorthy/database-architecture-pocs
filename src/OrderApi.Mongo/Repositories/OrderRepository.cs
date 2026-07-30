using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using OrderApi.Mongo.Data;
using OrderApi.Mongo.Models;

namespace OrderApi.Mongo.Repositories;

public class OrderRepository(MongoOrderDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(ObjectId id, CancellationToken ct = default) =>
        db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<List<Order>> GetAllAsync(CancellationToken ct = default) =>
        db.Orders.ToListAsync(ct);

    // Teaching point: this filters on a property INSIDE the embedded Items array.
    // The EF Core Mongo provider translates o.Items.Any(...) into a query against the
    // nested array (roughly equivalent to Mongo's own $elemMatch), all in one document read -
    // there is no join to a second collection like there would be in Postgres.
    public Task<List<Order>> GetByProductNameAsync(string productName, CancellationToken ct = default) =>
        db.Orders
            .Where(o => o.Items.Any(i => i.ProductName == productName))
            .ToListAsync(ct);

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public void Remove(Order order) => db.Orders.Remove(order);

    public async Task<bool> SaveChangesAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct) >= 0;
}
