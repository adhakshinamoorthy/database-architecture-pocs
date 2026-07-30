# OrderApi.Postgres

A small Order API that stores data in PostgreSQL, using EF Core. This project is here to help you
learn PostgreSQL, not to be a finished product.

## What this project teaches

PostgreSQL is a **relational** database. Data is split into tables that link to each other
(`orders` and `order_items`, joined by `OrderId`). This is different from MongoDB and Cosmos DB,
where you will see a single `Order` document that already contains its items inside it.

The one Postgres-only feature this project shows off is the **`jsonb` column**:

- The `Order.Metadata` property is just a `Dictionary<string, string>` in C#.
- In the database, it is stored as a single `jsonb` column - a flexible, schema-less bag of data,
  living right next to strict, typed columns like `TotalAmount`.
- A **GIN index** is added on that column, so PostgreSQL can search *inside* the JSON quickly,
  instead of reading every row.
- The `GET /api/orders/search?key=priority&value=high` endpoint uses this. Look at
  `Repositories/OrderRepository.cs` (`GetByMetadataTagAsync`) to see how `EF.Functions.JsonContains`
  turns a C# expression into a native Postgres query.

The takeaway: Postgres is not "only for strict, fixed schemas." You can mix strict columns and
flexible JSON in the very same table, which is one reason teams reach for it even when some of
their data does not fit neatly into rows and columns.

## Project layout

```
Controllers/   -> HTTP endpoints (thin, no logic)
Services/      -> business logic (calculating totals, mapping to DTOs)
Repositories/  -> all EF Core / database code lives here
Data/          -> the DbContext and model configuration
Models/        -> EF Core entities (map directly to tables)
DTOs/          -> request/response shapes returned by the API
Migrations/    -> empty on purpose - see "Migrations" section below
```

## Prerequisites

1. **.NET 10 SDK** installed.
2. **PostgreSQL** installed locally and running (no Docker needed) - version 14 or newer is fine.
3. A database named `orderdb_postgres`. Create it once with:
   ```
   psql -U postgres -c "CREATE DATABASE orderdb_postgres;"
   ```

## Configure the connection string

Supply the connection string at runtime; credentials are intentionally not committed:

```powershell
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=55432;Database=orderdb_postgres;Username=postgres;Password=<your-local-password>"
```

## Run it

```
cd src/OrderApi.Postgres
dotnet restore
dotnet run
```

On first run (in the `Development` environment), the app calls `Database.EnsureCreated()`, which
creates the database schema straight from the C# model. That is the fastest way to get started
with a POC.

Then open `OrderApi.Postgres.http` in VS Code (with the "REST Client" extension) or Visual Studio,
or import it into Postman, and try the requests.

## Migrations (the "real project" way)

`EnsureCreated()` is great for a quick POC, but it does not track schema changes over time and
cannot be used together with EF Core Migrations. In a real project, you would instead:

```
dotnet tool install --global dotnet-ef   # once, if you don't have it
dotnet ef migrations add InitialCreate
dotnet ef database update
```

If you switch to this approach, remove the `EnsureCreated()` call in `Program.cs` so the two
approaches don't conflict.

## A note on versions

NuGet package versions for .NET 10 / EF Core 10 are still moving fairly often as of mid-2026.
The versions pinned in the `.csproj` were current at the time this project was generated. Run
`dotnet list package --outdated` before you build on top of this to check for newer patches.

## Verification note

This project is included in the repository-wide restore, warning-free Release build, dependency
audit, and architecture contract tests. Database runtime behavior still requires a PostgreSQL
instance and should be verified for the target environment.
