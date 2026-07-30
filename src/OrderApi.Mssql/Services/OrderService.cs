using OrderApi.Mssql.DTOs;
using OrderApi.Mssql.Models;
using OrderApi.Mssql.Repositories;

namespace OrderApi.Mssql.Services;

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

    public async Task<List<OrderHistoryEntryResponse>> GetOrderHistoryAsync(Guid id, CancellationToken ct = default)
    {
        var history = await repository.GetHistoryAsync(id, ct);
        return history
            .Select(h => new OrderHistoryEntryResponse(h.Status.ToString(), h.TotalAmount, h.ValidFrom, h.ValidTo))
            .ToList();
    }

    public async Task<OrderResponse?> GetOrderAsOfAsync(Guid id, DateTime asOfUtc, CancellationToken ct = default)
    {
        var order = await repository.GetAsOfAsync(id, asOfUtc, ct);
        return order is null ? null : ToResponse(order);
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

    public async Task<bool> UpdateStatusAsync(Guid id, string status, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, ct);
        if (order is null || !Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsed))
        {
            return false;
        }

        // Every save here is what SQL Server uses to snapshot the "before" row into
        // OrdersHistory - that's what makes GetOrderHistoryAsync interesting to call
        // after a few status updates.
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
        order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductName, i.Quantity, i.UnitPrice)).ToList());
}
