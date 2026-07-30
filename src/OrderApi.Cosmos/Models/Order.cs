namespace OrderApi.Cosmos.Models;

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
    public string Id { get; set; } = Guid.NewGuid().ToString();

    // DB-specific teaching point for this project: CustomerId doubles as the
    // Cosmos DB PARTITION KEY (configured in Data/CosmosOrderDbContext.cs).
    // Cosmos physically splits a container's data across partitions by this value.
    // Queries that include CustomerId can be routed straight to one partition;
    // queries that don't have to fan out across every partition. See
    // Repositories/OrderRepository.cs for both kinds of query side by side.
    public Guid CustomerId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}
