namespace OrderApi.Postgres.Models;

// In Postgres this is its own table, joined back to Order by OrderId.
// This is the "normalized" way relational databases model a one-to-many relationship.
public class OrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
}
