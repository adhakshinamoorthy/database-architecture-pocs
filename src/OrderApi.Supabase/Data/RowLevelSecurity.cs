namespace OrderApi.Supabase.Data;

// EF Core's fluent API has no concept of "Row Level Security" - RLS is a PostgreSQL feature
// that Supabase leans on heavily for its own security model (it's how Supabase ties rows
// to the logged-in user via auth.uid() when you go through their client libraries /
// PostgREST layer). Since this project talks to Postgres directly through EF Core - not
// through Supabase's PostgREST layer - we simulate the same idea with our own session
// variable ("app.current_customer_id") instead of a JWT claim. See this project's README
// for how that compares to Supabase's own auth.uid()-based policies.
//
// In a real project this SQL would live inside an EF Core migration's Up() method
// (migrationBuilder.Sql(...)) instead of being run by hand like this POC does.
public static class RowLevelSecurity
{
    public const string EnableOnOrders = """
        ALTER TABLE orders ENABLE ROW LEVEL SECURITY;

        DROP POLICY IF EXISTS orders_owner_access ON orders;

        CREATE POLICY orders_owner_access ON orders
            FOR ALL
            USING (customer_id = current_setting('app.current_customer_id', true)::uuid)
            WITH CHECK (customer_id = current_setting('app.current_customer_id', true)::uuid);
        """;
}
