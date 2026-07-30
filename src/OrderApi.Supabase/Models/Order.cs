namespace OrderApi.Supabase.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // DB-specific teaching point for this project: CustomerId is what the Row Level
    // Security policy (Data/RowLevelSecurity.cs) checks on every query. A row is only
    // visible or writable when CustomerId matches the "current customer" the caller has
    // set for the current transaction. See Repositories/OrderRepository.cs for how that
    // gets set from .NET code.
    public Guid CustomerId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}
