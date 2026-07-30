namespace OrderApi.MySql.Data;

// EF Core's fluent API has no first-class way to declare a MySQL FULLTEXT index, so this
// is raw SQL, executed once at startup (see Program.cs). In a real project this SQL would
// live inside an EF Core migration's Up() method (migrationBuilder.Sql(...)) instead of
// being run by hand like this POC does.
public static class FullTextSearch
{
    // Requires MySQL 8.0.29+ for "IF NOT EXISTS" on ADD INDEX; drop that clause on older
    // MySQL versions and instead check information_schema before running this.
    public const string CreateIndexOnNotes =
        "ALTER TABLE orders ADD FULLTEXT INDEX IF NOT EXISTS ft_orders_notes (Notes);";
}
