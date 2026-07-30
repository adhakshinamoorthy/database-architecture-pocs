using Microsoft.EntityFrameworkCore;
using OrderApi.MySql.Data;
using OrderApi.MySql.Models;

namespace OrderApi.MySql.Repositories;

public class OrderRepository(MySqlOrderDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<List<Order>> GetAllAsync(CancellationToken ct = default) =>
        db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync(ct);

    // Teaching point: LINQ has no way to express MATCH ... AGAINST, so this drops to raw
    // SQL with FromSqlInterpolated. "SELECT *" is required here (not a partial column
    // list) so EF Core has everything it needs to materialize a full Order entity.
    // NATURAL LANGUAGE MODE treats searchTerm as a phrase and ranks by relevance internally
    // even though we don't ask for the score back here.
    public Task<List<Order>> SearchByNotesAsync(string searchTerm, CancellationToken ct = default) =>
        db.Orders
            .FromSqlInterpolated($"""
                SELECT * FROM orders
                WHERE MATCH(Notes) AGAINST ({searchTerm} IN NATURAL LANGUAGE MODE)
                """)
            .ToListAsync(ct);

    // Teaching point: Database.SqlQuery<T>() runs raw SQL that returns a plain projection
    // (not a tracked entity) - perfect for pulling back MySQL's own relevance score
    // alongside the row, which plain LINQ over the DbSet cannot do.
    public Task<List<NotesSearchResult>> SearchByNotesRankedAsync(string searchTerm, CancellationToken ct = default) =>
        db.Database.SqlQuery<NotesSearchResult>($"""
            SELECT Id, Notes, MATCH(Notes) AGAINST ({searchTerm} IN NATURAL LANGUAGE MODE) AS Relevance
            FROM orders
            WHERE MATCH(Notes) AGAINST ({searchTerm} IN NATURAL LANGUAGE MODE)
            ORDER BY Relevance DESC
            """)
            .ToListAsync(ct);

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public void Remove(Order order) => db.Orders.Remove(order);

    public async Task<bool> SaveChangesAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct) >= 0;
}
