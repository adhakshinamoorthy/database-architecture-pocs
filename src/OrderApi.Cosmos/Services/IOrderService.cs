using OrderApi.Cosmos.DTOs;

namespace OrderApi.Cosmos.Services;

public interface IOrderService
{
    Task<OrderResponse?> GetOrderAsync(string id, Guid customerId, CancellationToken ct = default);
    Task<List<OrderResponse>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken ct = default);
    Task<List<OrderResponse>> GetOrdersByStatusAsync(string status, CancellationToken ct = default);
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<bool> UpdateStatusAsync(string id, Guid customerId, string status, CancellationToken ct = default);
    Task<bool> DeleteOrderAsync(string id, Guid customerId, CancellationToken ct = default);
}
