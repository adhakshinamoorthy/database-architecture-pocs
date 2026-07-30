using Microsoft.EntityFrameworkCore;
using OrderApi.Supabase.Data;
using OrderApi.Supabase.Models;

namespace OrderApi.Supabase.Repositories;

public class OrderRepository(SupabaseOrderDbContext db) : IOrderRepository
{
    // Teaching point: the RLS policy in Data/RowLevelSecurity.cs checks a session variable
    // called "app.current_customer_id" on every row. set_config(..., true) scopes that
    // setting to the CURRENT TRANSACTION only (like SQL's "SET LOCAL"). That matters:
    // Supabase's connection pooler can hand different logical requests the same physical
    // connection, so anything set at the session/connection level (not the transaction
    // level) could leak between unrelated requests. Wrapping every unit of work in its own
    // transaction and using set_config's transaction-scoped form avoids that entirely.
    private async Task<T> WithRlsContextAsync<T>(Guid customerId, Func<Task<T>> action, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.current_customer_id', {customerId.ToString()}, true)", ct);

        var result = await action();
        await transaction.CommitAsync(ct);
        return result;
    }

    public Task<Order?> GetByIdAsync(Guid id, Guid customerId, CancellationToken ct = default) =>
        WithRlsContextAsync(customerId, () =>
            db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct), ct);

    public Task<List<Order>> GetAllForCustomerAsync(Guid customerId, CancellationToken ct = default) =>
        WithRlsContextAsync(customerId, () =>
            db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync(ct), ct);

    // No RLS context is set here on purpose. With RLS enabled and no permissive default,
    // Postgres denies access to every row unless a policy explicitly allows it - so this
    // returns an empty list even if other customers' orders exist in the table. That's the
    // "default deny" behaviour RLS is built around, made visible.
    public Task<List<Order>> GetAllWithoutRlsContextAsync(CancellationToken ct = default) =>
        db.Orders.AsNoTracking().ToListAsync(ct);

    public Task<Order> CreateAsync(Order order, Guid customerId, CancellationToken ct = default) =>
        WithRlsContextAsync(customerId, async () =>
        {
            // The policy's WITH CHECK clause is enforced here too: an INSERT whose
            // CustomerId doesn't match app.current_customer_id would be rejected by
            // Postgres itself, not by any check we write in C#.
            await db.Orders.AddAsync(order, ct);
            await db.SaveChangesAsync(ct);
            return order;
        }, ct);

    public Task<bool> UpdateStatusAsync(Guid id, Guid customerId, OrderStatus status, CancellationToken ct = default) =>
        WithRlsContextAsync(customerId, async () =>
        {
            var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct);
            if (order is null) return false;

            order.Status = status;
            return await db.SaveChangesAsync(ct) >= 0;
        }, ct);

    public Task<bool> DeleteAsync(Guid id, Guid customerId, CancellationToken ct = default) =>
        WithRlsContextAsync(customerId, async () =>
        {
            var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct);
            if (order is null) return false;

            db.Orders.Remove(order);
            return await db.SaveChangesAsync(ct) >= 0;
        }, ct);
}
