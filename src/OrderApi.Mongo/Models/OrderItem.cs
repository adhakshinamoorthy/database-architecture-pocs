namespace OrderApi.Mongo.Models;

// No Id, no OrderId here on purpose - this class only ever exists nested
// inside an Order document, never as its own row/collection.
public class OrderItem
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
