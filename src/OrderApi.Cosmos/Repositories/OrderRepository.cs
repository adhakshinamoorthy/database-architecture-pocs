using Microsoft.EntityFrameworkCore;
using OrderApi.Cosmos.Data;
using OrderApi.Cosmos.Models;

namespace OrderApi.Cosmos.Repositories;

public class OrderRepository(CosmosOrderDbContext db) : IOrderRepository
{
    // FAST PATH: WithPartitionKey tells Cosmos exactly which physical partition to read from,
    // so this query touches one partition instead of scanning the whole container.
    // The value passed here must match the type of the partition key property (Guid, here).
    public Task<Order?> GetByIdAsync(string id, Guid customerId, CancellationToken ct = default) =>
        db.Orders
            .WithPartitionKey(customerId)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<List<Order>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default) =>
        db.Orders
            .WithPartitionKey(customerId)
            .ToListAsync(ct);

    // SLOWER, CROSS-PARTITION PATH: no partition key given, so Cosmos has to fan this query
    // out to every partition and merge the results before returning them. That's fine for a
    // POC or low request volume - at real scale, this is the query pattern partition key
    // design is meant to avoid, because every partition gets touched (and billed for) on
    // every call.
    public Task<List<Order>> GetByStatusAsync(OrderStatus status, CancellationToken ct = default) =>
        db.Orders.Where(o => o.Status == status).ToListAsync(ct);

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public void Remove(Order order) => db.Orders.Remove(order);

    public async Task<bool> SaveChangesAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct) >= 0;
}
