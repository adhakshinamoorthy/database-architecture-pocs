using Microsoft.EntityFrameworkCore;
using OrderApi.Mssql.Data;
using OrderApi.Mssql.Models;

namespace OrderApi.Mssql.Repositories;

public class OrderRepository(MssqlOrderDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<List<Order>> GetAllAsync(CancellationToken ct = default) =>
        db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync(ct);

    // Teaching point: TemporalAll() reads every row-version SQL Server has ever kept for
    // this table - both the current row (from "orders") and every past version (from the
    // auto-generated "OrdersHistory" table) - as one combined result set. ValidFrom/ValidTo
    // are shadow properties, so they're read with EF.Property<T>(...) instead of a normal
    // member access.
    public Task<List<OrderHistorySnapshot>> GetHistoryAsync(Guid id, CancellationToken ct = default) =>
        db.Orders
            .TemporalAll()
            .Where(o => o.Id == id)
            .OrderBy(o => EF.Property<DateTime>(o, "ValidFrom"))
            .Select(o => new OrderHistorySnapshot(
                o.Status,
                o.TotalAmount,
                EF.Property<DateTime>(o, "ValidFrom"),
                EF.Property<DateTime>(o, "ValidTo")))
            .ToListAsync(ct);

    // Teaching point: TemporalAsOf(x) rewinds the whole query to "what was true at time x",
    // straight from SQL Server, with no manual "effective date" filtering logic needed.
    // Items are intentionally NOT included here: only the "orders" table is versioned in
    // this project, so joining it to today's OrderItems could be misleading for a past
    // point in time.
    public Task<Order?> GetAsOfAsync(Guid id, DateTime asOfUtc, CancellationToken ct = default) =>
        db.Orders
            .TemporalAsOf(asOfUtc)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public void Remove(Order order) => db.Orders.Remove(order);

    public async Task<bool> SaveChangesAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct) >= 0;
}
