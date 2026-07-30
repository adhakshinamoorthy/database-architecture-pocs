namespace OrderApi.Supabase.DTOs;

public record CreateOrderItemRequest(string ProductName, int Quantity, decimal UnitPrice);

public record CreateOrderRequest(Guid CustomerId, List<CreateOrderItemRequest> Items);

public record UpdateOrderStatusRequest(string Status);

public record OrderItemResponse(Guid Id, string ProductName, int Quantity, decimal UnitPrice);

public record OrderResponse(
    Guid Id,
    Guid CustomerId,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    List<OrderItemResponse> Items);
