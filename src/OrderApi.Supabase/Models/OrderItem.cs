namespace OrderApi.Supabase.Models;

// A normal relational table, joined back to Order by OrderId - same normalized shape
// as OrderApi.Postgres. Row Level Security is only applied to "orders" in this project
// (see Data/RowLevelSecurity.cs); order_items is intentionally left out to keep the
// teaching point focused.
public class OrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
}
