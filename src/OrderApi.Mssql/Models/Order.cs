namespace OrderApi.Mssql.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    // DB-specific teaching point for this project: this table is configured (in
    // Data/MssqlOrderDbContext.cs) as a SQL Server SYSTEM-VERSIONED TEMPORAL TABLE.
    // Every time a row here is updated or deleted, SQL Server automatically copies the
    // "before" version into a history table (OrdersHistory) - no triggers, no manual
    // audit columns, no application code required. The ValidFrom/ValidTo period columns
    // that make this work are added by EF Core as "shadow properties": they exist in the
    // database but deliberately have no matching C# property here, which is why you won't
    // see them on this class.
}
