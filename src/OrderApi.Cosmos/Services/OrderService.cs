using OrderApi.Cosmos.DTOs;
using OrderApi.Cosmos.Models;
using OrderApi.Cosmos.Repositories;

namespace OrderApi.Cosmos.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<OrderResponse?> GetOrderAsync(string id, Guid customerId, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, customerId, ct);
        return order is null ? null : ToResponse(order);
    }

    public async Task<List<OrderResponse>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken ct = default)
    {
        var orders = await repository.GetByCustomerAsync(customerId, ct);
        return orders.Select(ToResponse).ToList();
    }

    public async Task<List<OrderResponse>> GetOrdersByStatusAsync(string status, CancellationToken ct = default)
    {
        if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsed))
        {
            return [];
        }

        var orders = await repository.GetByStatusAsync(parsed, ct);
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

        await repository.AddAsync(order, ct);
        await repository.SaveChangesAsync(ct);

        return ToResponse(order);
    }

    public async Task<bool> UpdateStatusAsync(string id, Guid customerId, string status, CancellationToken ct = default)
    {
        if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsed)) return false;

        var order = await repository.GetByIdAsync(id, customerId, ct);
        if (order is null) return false;

        order.Status = parsed;
        return await repository.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteOrderAsync(string id, Guid customerId, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, customerId, ct);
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
        order.Items.Select(i => new OrderItemResponse(i.ProductName, i.Quantity, i.UnitPrice)).ToList());
}
