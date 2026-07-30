using OrderApi.Postgres.Models;

namespace OrderApi.Postgres.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Order>> GetAllAsync(CancellationToken ct = default);

    // DB-specific teaching point: search orders whose jsonb Metadata contains a given key/value.
    Task<List<Order>> GetByMetadataTagAsync(string key, string value, CancellationToken ct = default);

    Task AddAsync(Order order, CancellationToken ct = default);
    void Remove(Order order);
    Task<bool> SaveChangesAsync(CancellationToken ct = default);
}
