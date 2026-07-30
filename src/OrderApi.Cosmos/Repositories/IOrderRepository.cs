using OrderApi.Cosmos.Models;

namespace OrderApi.Cosmos.Repositories;

public interface IOrderRepository
{
    // Needs the partition key (CustomerId) to do a fast, single-partition lookup.
    Task<Order?> GetByIdAsync(string id, Guid customerId, CancellationToken ct = default);

    // Fast: scoped to a single partition.
    Task<List<Order>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default);

    // Slower: no partition key available, so this fans out across every partition.
    Task<List<Order>> GetByStatusAsync(OrderStatus status, CancellationToken ct = default);

    Task AddAsync(Order order, CancellationToken ct = default);
    void Remove(Order order);
    Task<bool> SaveChangesAsync(CancellationToken ct = default);
}
