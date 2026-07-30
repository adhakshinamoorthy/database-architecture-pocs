using Microsoft.EntityFrameworkCore;
using OrderApi.Postgres.Data;
using OrderApi.Postgres.Models;

namespace OrderApi.Postgres.Repositories;

public class OrderRepository(PostgresOrderDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<List<Order>> GetAllAsync(CancellationToken ct = default) =>
        db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync(ct);

    // Teaching point: EF.Functions.JsonContains pushes the search DOWN into Postgres
    // (it becomes a "@>" jsonb containment query using the GIN index), instead of pulling
    // every order into memory and checking the dictionary in C#.
    // Note: verify the exact helper name/signature against your installed Npgsql.EntityFrameworkCore.PostgreSQL
    // version's docs - this API has moved slightly between versions.
    public Task<List<Order>> GetByMetadataTagAsync(string key, string value, CancellationToken ct = default)
    {
        var searchJson = $$"""{"{{key}}": "{{value}}"}""";

        return db.Orders
            .Include(o => o.Items)
            .Where(o => EF.Functions.JsonContains(o.Metadata, searchJson))
            .ToListAsync(ct);
    }

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public void Remove(Order order) => db.Orders.Remove(order);

    public async Task<bool> SaveChangesAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct) >= 0;
}
