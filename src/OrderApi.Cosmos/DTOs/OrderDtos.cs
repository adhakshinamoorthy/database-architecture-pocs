namespace OrderApi.Cosmos.DTOs;

public record CreateOrderItemRequest(string ProductName, int Quantity, decimal UnitPrice);

public record CreateOrderRequest(Guid CustomerId, List<CreateOrderItemRequest> Items);

public record UpdateOrderStatusRequest(string Status);

public record OrderItemResponse(string ProductName, int Quantity, decimal UnitPrice);

public record OrderResponse(
    string Id,
    Guid CustomerId,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    List<OrderItemResponse> Items);
