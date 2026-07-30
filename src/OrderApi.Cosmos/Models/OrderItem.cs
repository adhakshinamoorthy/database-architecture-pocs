namespace OrderApi.Cosmos.Models;

// Like the Mongo project, items are embedded inside the parent Order document -
// that part of the "document database" story is the same for Cosmos DB's NoSQL API.
public class OrderItem
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
