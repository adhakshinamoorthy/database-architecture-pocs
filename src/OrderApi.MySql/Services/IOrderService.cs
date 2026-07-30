using OrderApi.MySql.DTOs;

namespace OrderApi.MySql.Services;

public interface IOrderService
{
    Task<OrderResponse?> GetOrderAsync(Guid id, CancellationToken ct = default);
    Task<List<OrderResponse>> GetAllOrdersAsync(CancellationToken ct = default);
    Task<List<OrderResponse>> SearchByNotesAsync(string searchTerm, CancellationToken ct = default);
    Task<List<NotesSearchResultResponse>> SearchByNotesRankedAsync(string searchTerm, CancellationToken ct = default);
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<bool> UpdateStatusAsync(Guid id, string status, CancellationToken ct = default);
    Task<bool> DeleteOrderAsync(Guid id, CancellationToken ct = default);
}
