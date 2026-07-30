using MongoDB.Bson;
using OrderApi.Mongo.DTOs;
using OrderApi.Mongo.Models;
using OrderApi.Mongo.Repositories;

namespace OrderApi.Mongo.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<OrderResponse?> GetOrderAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var objectId)) return null;

        var order = await repository.GetByIdAsync(objectId, ct);
        return order is null ? null : ToResponse(order);
    }

    public async Task<List<OrderResponse>> GetAllOrdersAsync(CancellationToken ct = default)
    {
        var orders = await repository.GetAllAsync(ct);
        return orders.Select(ToResponse).ToList();
    }

    public async Task<List<OrderResponse>> GetOrdersByProductNameAsync(string productName, CancellationToken ct = default)
    {
        var orders = await repository.GetByProductNameAsync(productName, ct);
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

    public async Task<bool> UpdateStatusAsync(string id, string status, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var objectId)) return false;
        if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsed)) return false;

        var order = await repository.GetByIdAsync(objectId, ct);
        if (order is null) return false;

        order.Status = parsed;
        return await repository.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteOrderAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var objectId)) return false;

        var order = await repository.GetByIdAsync(objectId, ct);
        if (order is null) return false;

        repository.Remove(order);
        return await repository.SaveChangesAsync(ct);
    }

    private static OrderResponse ToResponse(Order order) => new(
        order.Id.ToString(),
        order.CustomerId,
        order.OrderDate,
        order.Status.ToString(),
        order.TotalAmount,
        order.Items.Select(i => new OrderItemResponse(i.ProductName, i.Quantity, i.UnitPrice)).ToList());
}
