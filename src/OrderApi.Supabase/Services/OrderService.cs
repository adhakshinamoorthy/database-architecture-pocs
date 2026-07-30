using OrderApi.Supabase.DTOs;
using OrderApi.Supabase.Models;
using OrderApi.Supabase.Repositories;

namespace OrderApi.Supabase.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<OrderResponse?> GetOrderAsync(Guid id, Guid customerId, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, customerId, ct);
        return order is null ? null : ToResponse(order);
    }

    public async Task<List<OrderResponse>> GetOrdersForCustomerAsync(Guid customerId, CancellationToken ct = default)
    {
        var orders = await repository.GetAllForCustomerAsync(customerId, ct);
        return orders.Select(ToResponse).ToList();
    }

    public async Task<List<OrderResponse>> GetOrdersWithoutRlsContextAsync(CancellationToken ct = default)
    {
        var orders = await repository.GetAllWithoutRlsContextAsync(ct);
        return orders.Select(ToResponse).ToList();
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var order = new Order
        {
            CustomerId = request.CustomerId,
            Items = request.Items.Select(i => new OrderItem
            {
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);

        var created = await repository.CreateAsync(order, request.CustomerId, ct);
        return ToResponse(created);
    }

    public async Task<bool> UpdateStatusAsync(Guid id, Guid customerId, string status, CancellationToken ct = default)
    {
        if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsed)) return false;

        return await repository.UpdateStatusAsync(id, customerId, parsed, ct);
    }

    public Task<bool> DeleteOrderAsync(Guid id, Guid customerId, CancellationToken ct = default) =>
        repository.DeleteAsync(id, customerId, ct);

    private static OrderResponse ToResponse(Order order) => new(
        order.Id,
        order.CustomerId,
        order.OrderDate,
        order.Status.ToString(),
        order.TotalAmount,
        order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductName, i.Quantity, i.UnitPrice)).ToList());
}
