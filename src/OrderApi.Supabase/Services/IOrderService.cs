using OrderApi.Supabase.DTOs;

namespace OrderApi.Supabase.Services;

public interface IOrderService
{
    Task<OrderResponse?> GetOrderAsync(Guid id, Guid customerId, CancellationToken ct = default);
    Task<List<OrderResponse>> GetOrdersForCustomerAsync(Guid customerId, CancellationToken ct = default);
    Task<List<OrderResponse>> GetOrdersWithoutRlsContextAsync(CancellationToken ct = default);
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<bool> UpdateStatusAsync(Guid id, Guid customerId, string status, CancellationToken ct = default);
    Task<bool> DeleteOrderAsync(Guid id, Guid customerId, CancellationToken ct = default);
}
