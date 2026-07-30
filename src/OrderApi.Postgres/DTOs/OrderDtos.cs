namespace OrderApi.Postgres.DTOs;

public record CreateOrderItemRequest(string ProductName, int Quantity, decimal UnitPrice);

public record CreateOrderRequest(
    Guid CustomerId,
    List<CreateOrderItemRequest> Items,
    Dictionary<string, string>? Metadata = null);

public record UpdateOrderStatusRequest(string Status);

public record OrderItemResponse(Guid Id, string ProductName, int Quantity, decimal UnitPrice);

public record OrderResponse(
    Guid Id,
    Guid CustomerId,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    Dictionary<string, string> Metadata,
    List<OrderItemResponse> Items);
