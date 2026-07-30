# OrderApi.Supabase

A small Order API that stores data in Supabase, using EF Core. This project is here to help you
learn Supabase's take on PostgreSQL, not to be a finished product.

## Important: this project needs a cloud Supabase project, not a local install

Every other project in this solution runs against a database installed directly on your
machine, no Docker required. Supabase doesn't fit that pattern:

- Supabase's local development option (the Supabase CLI's `supabase start`) works by running
  the whole Supabase stack - Postgres, Auth, Studio, and more - **in Docker containers**.
- There is no official non-Docker, natively-installable "Supabase Server" - Supabase itself is
  a hosted platform built on top of plain PostgreSQL, plus extra services layered on top.

So for this project specifically, the realistic no-Docker path is a **free Supabase cloud
project** (https://supabase.com - the free tier is enough for this POC). If you'd rather stay
fully local and offline, run PostgreSQL locally instead and use `OrderApi.Postgres`, which
already covers the "plain Postgres" side of things - this project's whole reason to exist is the
Supabase-flavored feature below, not another plain-Postgres demo.

## What this project teaches

Supabase **is** PostgreSQL - there's no separate "Supabase EF Core provider"; this project uses
the exact same `Npgsql.EntityFrameworkCore.PostgreSQL` package as `OrderApi.Postgres`, just
pointed at a Supabase-hosted connection string. What makes a Supabase-backed project feel
different day to day is how central **Row Level Security (RLS)** is to its security model -
Supabase's own client libraries and PostgREST layer tie every query to `auth.uid()` from a JWT,
enforced by RLS policies on your tables.

This project connects directly through EF Core, bypassing Supabase's PostgREST/Auth layer
entirely - so `auth.uid()` isn't available the way it would be through Supabase's own client
libraries. Instead, it demonstrates the same underlying mechanism (RLS policies gating row
access) using an application-controlled session variable in place of a JWT claim:

- `Data/RowLevelSecurity.cs` contains the raw SQL that enables RLS on `orders` and adds a
  policy: a row is only visible or writable when `customer_id` matches a session variable
  called `app.current_customer_id`.
- `Repositories/OrderRepository.cs` (`WithRlsContextAsync`) sets that variable at the start of
  every unit of work, scoped to the current transaction only (via `set_config(..., true)`,
  the SQL equivalent of `SET LOCAL`). That scoping matters: Supabase's connection pooler can
  hand different logical requests the same physical connection, so anything set at the
  session/connection level instead of the transaction level could leak between requests.
- `GET /api/orders/without-rls-context` deliberately skips setting that variable, to show
  **default deny** in action: with RLS enabled and no permissive policy, Postgres hides every
  row rather than showing everything by default. Try creating orders for two different
  "customers" and calling this endpoint - you'll get an empty list back either way.

The takeaway: RLS moves access control out of scattered `WHERE customerId = ...` clauses in
application code and into the database itself, where it's enforced no matter what queries the
application (correctly or incorrectly) sends. Supabase leans on this heavily; the technique is
plain PostgreSQL and works anywhere, including in `OrderApi.Postgres` or `OrderApi.Mssql`'s
tables if you wanted to add it there too.

### How this differs from Supabase's own `auth.uid()` policies

If you called this same database through Supabase's own client libraries (`supabase-js`, etc.)
or PostgREST, a typical policy would check `auth.uid()` directly, which Supabase populates
automatically from the caller's JWT - no manual session-variable plumbing needed. That path
isn't available when connecting straight through EF Core/Npgsql the way this project does, which
is exactly why it's worth understanding the `set_config`-based technique here: it's the general
mechanism Supabase's own convenience wraps, applicable any time you're not going through
PostgREST.

## Why snake_case columns?

`Program.cs` calls `.UseSnakeCaseNamingConvention()` (from the `EFCore.NamingConventions`
package), so `CustomerId` becomes `customer_id`, `TotalAmount` becomes `total_amount`, and so on.
This isn't required by Supabase, but it matches the convention Supabase's own Studio/PostgREST
tooling defaults to, and it's what the raw SQL RLS policy in `Data/RowLevelSecurity.cs` expects.

## Project layout

```
Controllers/   -> HTTP endpoints (thin, no logic)
Services/      -> business logic (calculating totals, mapping to DTOs)
Repositories/  -> all EF Core / database code lives here, including the RLS context helper
Data/          -> the DbContext, plus the Row Level Security raw SQL
Models/        -> EF Core entities
DTOs/          -> request/response shapes returned by the API
```

## Prerequisites

1. **.NET 10 SDK** installed.
2. A **Supabase project** (free tier): create one at https://supabase.com/dashboard.
3. Your project's Postgres connection string, from **Project Settings → Database** in the
   Supabase dashboard.

## Configure the connection string

Supabase gives you a few different connection strings for the same database - this matters more
than it might look:

- **Direct connection** (port `5432`) - a normal Postgres connection. Simplest, and the safest
  default for EF Core.
- **Session pooler** (port `5432` via Supavisor, session mode) - also safe for EF Core; behaves
  like a normal long-lived connection per request.
- **Transaction pooler** (port `6543` via Supavisor, transaction mode) - built for
  serverless/high-connection-count scenarios, but it can silently break Npgsql's prepared
  statement caching, since a "connection" from the app's point of view may map to a different
  physical backend connection on every transaction. If you use this one, you'd need to disable
  Npgsql statement caching/multiplexing - not done in this POC.

Supply the direct connection string through user secrets; it is intentionally absent from
`appsettings.json`:

```
dotnet user-secrets set "ConnectionStrings:Supabase" "Host=<project-host>;Port=5432;Database=postgres;Username=<database-user>;Password=<database-password>;SSL Mode=Require"
```

## Run it

```
cd src/OrderApi.Supabase
dotnet restore
dotnet run
```

On first run (in the `Development` environment), the app calls `Database.EnsureCreated()` to
build the schema, then runs the raw SQL in `Data/RowLevelSecurity.cs` to enable RLS and add the
policy.

Then open `OrderApi.Supabase.http` in VS Code (with the "REST Client" extension) or Visual
Studio, or import it into Postman, and try the requests - create orders for two different
customer IDs, then compare `GET /api/orders?customerId=...` for each against
`GET /api/orders/without-rls-context`.

## Migrations (the "real project" way)

`EnsureCreated()` is fine for a quick POC. In a real project:

```
dotnet tool install --global dotnet-ef   # once, if you don't have it
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The RLS raw SQL from `Data/RowLevelSecurity.cs` would move into that migration's `Up()` method
via `migrationBuilder.Sql(...)`, and the manual `ExecuteSqlRawAsync` call in `Program.cs` would
be removed.

## A note on versions

NuGet package versions for .NET 10 / EF Core 10 are still moving fairly often as of mid-2026.
The versions pinned in the `.csproj` were current at the time this project was generated. Run
`dotnet list package --outdated` before you build on top of this to check for newer patches.

## Verification note

This project is included in the repository-wide restore, warning-free Release build, dependency
audit, and architecture contract tests. RLS behavior remains opt-in and must be validated against
a real Supabase project with both allowed and denied tenant scenarios.
