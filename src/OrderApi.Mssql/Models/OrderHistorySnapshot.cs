namespace OrderApi.Mssql.Models;

// Represents one row-version of an Order, as read back from SQL Server's automatically
// generated history table via EF Core's temporal query API (TemporalAll / TemporalAsOf).
// This is a plain projection, not an EF-tracked entity.
public record OrderHistorySnapshot(
    OrderStatus Status,
    decimal TotalAmount,
    DateTime ValidFrom,
    DateTime ValidTo);
