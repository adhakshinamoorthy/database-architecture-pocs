using OrderApi.Mssql.DTOs;

namespace OrderApi.Mssql.Services;

public interface IOrderService
{
    Task<OrderResponse?> GetOrderAsync(Guid id, CancellationToken ct = default);
    Task<List<OrderResponse>> GetAllOrdersAsync(CancellationToken ct = default);
    Task<List<OrderHistoryEntryResponse>> GetOrderHistoryAsync(Guid id, CancellationToken ct = default);
    Task<OrderResponse?> GetOrderAsOfAsync(Guid id, DateTime asOfUtc, CancellationToken ct = default);
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<bool> UpdateStatusAsync(Guid id, string status, CancellationToken ct = default);
    Task<bool> DeleteOrderAsync(Guid id, CancellationToken ct = default);
}
