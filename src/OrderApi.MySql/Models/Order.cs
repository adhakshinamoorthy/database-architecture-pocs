namespace OrderApi.MySql.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }

    // DB-specific teaching point for this project: Notes is free-form text (e.g. delivery
    // instructions, customer remarks). A MySQL FULLTEXT index on this column (created in
    // Data/FullTextSearch.cs) lets you search it with real natural-language relevance
    // ranking - not just a slow "LIKE '%word%'" scan.
    public string Notes { get; set; } = string.Empty;

    public List<OrderItem> Items { get; set; } = new();
}
