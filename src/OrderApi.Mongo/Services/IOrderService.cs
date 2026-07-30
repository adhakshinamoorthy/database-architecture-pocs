using OrderApi.Mongo.DTOs;

namespace OrderApi.Mongo.Services;

public interface IOrderService
{
    Task<OrderResponse?> GetOrderAsync(string id, CancellationToken ct = default);
    Task<List<OrderResponse>> GetAllOrdersAsync(CancellationToken ct = default);
    Task<List<OrderResponse>> GetOrdersByProductNameAsync(string productName, CancellationToken ct = default);
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<bool> UpdateStatusAsync(string id, string status, CancellationToken ct = default);
    Task<bool> DeleteOrderAsync(string id, CancellationToken ct = default);
}
