using MongoDB.Bson;

namespace OrderApi.Mongo.Models;

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}

public class Order
{
    // ObjectId is Mongo's native id type - a 12-byte value that already encodes a timestamp.
    public ObjectId Id { get; set; }

    public Guid CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }

    // DB-specific teaching point for this project:
    // Items live INSIDE the Order document as a nested array (an "embedded" or "owned"
    // collection). There is no separate "order_items collection" and no join - reading
    // one order is always a single document fetch, no matter how many items it has.
    public List<OrderItem> Items { get; set; } = new();
}
