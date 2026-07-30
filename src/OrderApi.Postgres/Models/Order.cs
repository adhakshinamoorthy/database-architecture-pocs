namespace OrderApi.Postgres.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }

    // DB-specific teaching point for this project:
    // Metadata is a free-form key/value bag stored in a single PostgreSQL "jsonb" column,
    // sitting right next to the strongly-typed relational columns above.
    // This shows that Postgres does not force an all-or-nothing choice between
    // "strict relational schema" and "flexible schema-less data" - you can have both,
    // column by column, in the same table.
    public Dictionary<string, string> Metadata { get; set; } = new();

    public List<OrderItem> Items { get; set; } = new();
}
