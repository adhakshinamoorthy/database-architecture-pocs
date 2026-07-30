# OrderApi.Mssql

A small Order API that stores data in Microsoft SQL Server, using EF Core. This project is here
to help you learn SQL Server, not to be a finished product.

## What this project teaches

Like PostgreSQL, SQL Server is a **relational** database - orders and items live in two linked
tables (`orders` and `order_items`). So instead of repeating the "relational vs document" story
already covered by the Postgres project, this one shows off a feature that's genuinely SQL
Server's own: **temporal tables** (system-versioning).

- `Data/MssqlOrderDbContext.cs` configures the `orders` table with `tb.IsTemporal(...)`.
- From that point on, SQL Server automatically copies the "before" version of a row into a
  history table (`OrdersHistory`) every time you `UPDATE` or `DELETE` it. No triggers, no manual
  `CreatedAt`/`ModifiedAt`/audit-log tables, no application code required - it happens inside the
  database engine itself.
- `GET /api/orders/{id}/history` uses `TemporalAll()` to read every version of one order, oldest
  first. Look at `Repositories/OrderRepository.cs` (`GetHistoryAsync`) to see it.
- `GET /api/orders/{id}/as-of?timestamp=...` uses `TemporalAsOf(...)` to answer "what did this
  order look like at this exact moment in the past?" - again, with no manual date-range filtering
  logic on your side.
- Try it: create an order, `PATCH` its status two or three times, then call the `/history`
  endpoint and watch every version show up automatically.

The takeaway: if "what changed, and when" is a real requirement for a table (orders, account
balances, prices, anything audited or regulated), SQL Server can carry that responsibility for
you at the schema level, instead of you hand-rolling audit tables and triggers in every project
that needs it.

### Why isn't `order_items` temporal too?

It could be - `tb.IsTemporal(...)` works the same way on any table. It's left out here on purpose,
so the one thing this project is teaching (temporal tables) stays easy to see in one place,
rather than being spread across two tables at once. Making `order_items` temporal too would be a
good exercise once the `orders` example makes sense.

## Project layout

```
Controllers/   -> HTTP endpoints (thin, no logic)
Services/      -> business logic (calculating totals, mapping to DTOs)
Repositories/  -> all EF Core / database code lives here, including the temporal queries
Data/          -> the DbContext and model configuration, including the IsTemporal() setup
Models/        -> EF Core entities
DTOs/          -> request/response shapes returned by the API
Migrations/    -> empty on purpose - see "Migrations" section below
```

## Prerequisites

1. **.NET 10 SDK** installed.
2. **SQL Server** installed and running locally (no Docker needed) - SQL Server 2016 or newer
   supports temporal tables; SQL Server Developer Edition (free) or SQL Server Express both work
   fine. LocalDB also works if that's what you already use for local development.
3. A database named `orderdb_mssql`. Create it once, e.g. with `sqlcmd`:
   ```
   sqlcmd -S localhost -Q "CREATE DATABASE orderdb_mssql;"
   ```

## Configure the connection string

The committed local default uses Windows Integrated Authentication:

```json
"Mssql": "Server=localhost;Database=orderdb_mssql;Trusted_Connection=True;TrustServerCertificate=True;"
```

When using SQL Authentication or the Compose container, place the full connection string in
`dotnet user-secrets` or `ConnectionStrings__Mssql`; do not commit the password. For LocalDB use
`Server=(localdb)\\mssqllocaldb;Database=orderdb_mssql;Trusted_Connection=True;`.

## Run it

```
cd src/OrderApi.Mssql
dotnet restore
dotnet run
```

On first run (in the `Development` environment), the app calls `Database.EnsureCreated()`, which
creates the database schema - including the temporal `orders` table and its `OrdersHistory`
companion table - straight from the C# model.

Then open `OrderApi.Mssql.http` in VS Code (with the "REST Client" extension) or Visual Studio,
or import it into Postman, and try the requests. Do the two `PATCH` status-update requests before
calling `/history`, so there's actually something to see.

## Migrations (the "real project" way)

`EnsureCreated()` is fine for a quick POC, but for a temporal table specifically, Migrations are
worth adopting sooner rather than later: changing a temporal table's schema has extra rules (SQL
Server needs `SYSTEM_VERSIONING` turned off before certain changes, and back on afterwards), and
EF Core's Migrations know how to generate that dance for you automatically. Doing it by hand is
easy to get wrong.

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
audit, and architecture contract tests. Temporal retention and query behavior should still be
validated against the target SQL Server environment.

## Adding this project to the existing DbPocs.sln

This project's source is self-contained under `OrderApi.Mssql/`. To wire it into the solution
you already have:

```
cd DbPocs
dotnet sln DbPocs.sln add src/OrderApi.Mssql/OrderApi.Mssql.csproj
```

(Or, without the SDK's `sln` command: open `DbPocs.sln` in Visual Studio, right-click the
solution → **Add** → **Existing Project...** → select `OrderApi.Mssql.csproj`.)
