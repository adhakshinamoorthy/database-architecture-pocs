namespace OrderApi.MySql.Models;

// A normal relational table, joined back to Order by OrderId - same normalized shape
// as OrderApi.Postgres and OrderApi.Mssql.
public class OrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
}
