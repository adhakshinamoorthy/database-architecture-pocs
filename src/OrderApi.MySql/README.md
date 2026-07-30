# OrderApi.MySql

A small Order API that stores data in MySQL, using EF Core. This project is here to help you
learn MySQL, not to be a finished product.

## Important: a heads-up on the EF Core provider

Please read this before you look at the `.csproj`.

The long-standing, community-standard EF Core provider for MySQL is
**`Pomelo.EntityFrameworkCore.MySql`**. As of mid-2026, that project has **not** shipped an
EF Core 10-compatible release, and its maintainer has gone quiet with no public ETA. Several
tools in the wider EF Core ecosystem (EF Core Power Tools, EFCore.BulkExtensions) have hit the
same wall.

In response, a community fork - **`Microting.EntityFrameworkCore.MySql`** - picked up EF Core 10
support and has published working releases (this project uses `10.0.8`). It is a drop-in
replacement: same API shape, same underlying `MySqlConnector` driver, just a different package
name and namespace.

This project uses the Microting fork so it actually runs on .NET 10 / EF Core 10 today. Two
things worth doing before you build on top of this:

1. Check whether Pomelo itself has shipped EF Core 10 support by the time you read this - if it
   has, you may prefer to switch back to the original, more widely-used package.
2. Either way, treat this corner of the .NET/MySQL ecosystem as less stable than the
   Postgres/SQL Server providers used elsewhere in this solution, and re-check before depending
   on it for anything beyond a POC.

## What this project teaches

Like PostgreSQL and SQL Server, MySQL is a **relational** database - orders and items live in two
linked tables. The MySQL-specific feature this project shows off is **full-text search**:

- `Order.Notes` is a free-text column (e.g. delivery instructions, customer remarks).
- `Data/FullTextSearch.cs` creates a `FULLTEXT` index on that column with raw SQL, because
  EF Core's fluent API has no first-class concept of a MySQL FULLTEXT index.
- `Repositories/OrderRepository.cs` shows two ways to use it:
  - `SearchByNotesAsync` uses `FromSqlInterpolated` with `MATCH(Notes) AGAINST (... IN NATURAL
    LANGUAGE MODE)` to get back full `Order` entities that match.
  - `SearchByNotesRankedAsync` uses `Database.SqlQuery<T>()` (a keyless, non-entity raw SQL
    query) to pull back MySQL's own relevance score for each match, sorted best-first -
    something no amount of LINQ can express, because it's not a concept EF Core's query
    model has a place for.

The bigger takeaway, which applies well beyond MySQL: **EF Core's LINQ/fluent API is a big
surface, but it isn't the whole database.** Knowing when and how to drop into raw, provider-native
SQL - and how to get the results back into your C# code cleanly - is a core EF Core skill, not an
escape hatch you should feel bad about reaching for.

## Project layout

```
Controllers/   -> HTTP endpoints (thin, no logic)
Services/      -> business logic (calculating totals, mapping to DTOs)
Repositories/  -> all EF Core / database code lives here, including the raw SQL search queries
Data/          -> the DbContext, plus the FULLTEXT index raw SQL
Models/        -> EF Core entities, plus a plain projection type for ranked search results
DTOs/          -> request/response shapes returned by the API
```

## Prerequisites

1. **.NET 10 SDK** installed.
2. **MySQL Server** installed and running locally (no Docker needed) - MySQL 8.0.29 or newer,
   so that `ADD FULLTEXT INDEX IF NOT EXISTS` is available.
3. A database named `orderdb_mysql`. Create it once:
   ```
   mysql -u root -p -e "CREATE DATABASE orderdb_mysql;"
   ```

## Configure the connection string

Supply the connection string at runtime; credentials are intentionally not committed:

```powershell
dotnet user-secrets set "ConnectionStrings:MySql" "Server=localhost;Port=53306;Database=orderdb_mysql;User=root;Password=<your-local-password>;"
```

## Run it

```
cd src/OrderApi.MySql
dotnet restore
dotnet run
```

On first run (in the `Development` environment), the app calls `Database.EnsureCreated()` to
build the schema, then runs the raw SQL in `Data/FullTextSearch.cs` to add the `FULLTEXT` index.

Then open `OrderApi.MySql.http` in VS Code (with the "REST Client" extension) or Visual Studio,
or import it into Postman, and try the requests. Create the two sample orders first so the
search endpoints have something to find and rank.

## Migrations (the "real project" way)

`EnsureCreated()` is fine for a quick POC, but it doesn't track schema changes over time. In a
real project:

```
dotnet tool install --global dotnet-ef   # once, if you don't have it
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The `FULLTEXT` index raw SQL from `Data/FullTextSearch.cs` would move into that migration's
`Up()` method via `migrationBuilder.Sql(...)`, and the manual `ExecuteSqlRawAsync` call in
`Program.cs` would be removed.

## A note on versions

NuGet package versions for .NET 10 / EF Core 10 are still moving fairly often as of mid-2026 -
this is especially true for the MySQL provider, per the note at the top of this README. The
versions pinned in the `.csproj` were current at the time this project was generated. Run
`dotnet list package --outdated` before you build on top of this to check for newer patches.

## Verification note

This project is included in the repository-wide restore, warning-free Release build, dependency
audit, and architecture contract tests. FULLTEXT behavior should still be tested with realistic
language, tokenization, and dataset requirements.
