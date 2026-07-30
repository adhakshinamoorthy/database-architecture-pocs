using OrderApi.Supabase.Models;

namespace OrderApi.Supabase.Repositories;

public interface IOrderRepository
{
    // Every method that should respect Row Level Security takes a customerId, which is
    // used to set the session variable the RLS policy checks - see OrderRepository for
    // exactly how.
    Task<Order?> GetByIdAsync(Guid id, Guid customerId, CancellationToken ct = default);
    Task<List<Order>> GetAllForCustomerAsync(Guid customerId, CancellationToken ct = default);

    // DB-specific teaching point: deliberately does NOT set the RLS session variable, to
    // demonstrate what "default deny" looks like when Row Level Security is enabled.
    Task<List<Order>> GetAllWithoutRlsContextAsync(CancellationToken ct = default);

    Task<Order> CreateAsync(Order order, Guid customerId, CancellationToken ct = default);
    Task<bool> UpdateStatusAsync(Guid id, Guid customerId, OrderStatus status, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid customerId, CancellationToken ct = default);
}
