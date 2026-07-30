using OrderApi.Mssql.Models;

namespace OrderApi.Mssql.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Order>> GetAllAsync(CancellationToken ct = default);

    // DB-specific teaching points: SQL Server temporal table queries.
    // Full change history for one order, oldest first.
    Task<List<OrderHistorySnapshot>> GetHistoryAsync(Guid id, CancellationToken ct = default);

    // What this order looked like at a specific point in time.
    Task<Order?> GetAsOfAsync(Guid id, DateTime asOfUtc, CancellationToken ct = default);

    Task AddAsync(Order order, CancellationToken ct = default);
    void Remove(Order order);
    Task<bool> SaveChangesAsync(CancellationToken ct = default);
}
