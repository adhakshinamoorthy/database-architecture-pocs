using OrderApi.Postgres.DTOs;
using OrderApi.Postgres.Models;
using OrderApi.Postgres.Repositories;

namespace OrderApi.Postgres.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<OrderResponse?> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, ct);
        return order is null ? null : ToResponse(order);
    }

    public async Task<List<OrderResponse>> GetAllOrdersAsync(CancellationToken ct = default)
    {
        var orders = await repository.GetAllAsync(ct);
        return orders.Select(ToResponse).ToList();
    }

    public async Task<List<OrderResponse>> GetOrdersByMetadataAsync(string key, string value, CancellationToken ct = default)
    {
        var orders = await repository.GetByMetadataTagAsync(key, value, ct);
        return orders.Select(ToResponse).ToList();
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var order = new Order
        {
            CustomerId = request.CustomerId,
            Metadata = request.Metadata ?? new Dictionary<string, string>(),
            Items = request.Items.Select(i => new OrderItem
            {
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);

        await repository.AddAsync(order, ct);
        await repository.SaveChangesAsync(ct);

        return ToResponse(order);
    }

    public async Task<bool> UpdateStatusAsync(Guid id, string status, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, ct);
        if (order is null || !Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsed))
        {
            return false;
        }

        order.Status = parsed;
        return await repository.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, ct);
        if (order is null) return false;

        repository.Remove(order);
        return await repository.SaveChangesAsync(ct);
    }

    private static OrderResponse ToResponse(Order order) => new(
        order.Id,
        order.CustomerId,
        order.OrderDate,
        order.Status.ToString(),
        order.TotalAmount,
        order.Metadata,
        order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductName, i.Quantity, i.UnitPrice)).ToList());
}
