# OrderApi.Cosmos

A small Order API that stores data in Azure Cosmos DB (NoSQL API), using EF Core. This project
is here to help you learn Cosmos DB, not to be a finished product.

## What this project teaches

Cosmos DB is a **document database**, like MongoDB - one `Order` document holds its items inside
it, no join needed. But Cosmos adds one extra idea on top that MongoDB (in its default,
un-sharded setup) does not force on you day one: **partitioning**.

The Cosmos-only feature this project shows off is the **partition key**:

- `Order.CustomerId` is marked as the partition key in `Data/CosmosOrderDbContext.cs`
  (`entity.HasPartitionKey(o => o.CustomerId)`).
- Cosmos physically splits the `orders` container's data into partitions, grouped by this value.
  Every order for the same customer lands in the same partition.
- `Repositories/OrderRepository.cs` shows both sides of the tradeoff, side by side:
  - `GetByIdAsync` / `GetByCustomerAsync` use `.WithPartitionKey(customerId)`. Cosmos can go
    straight to the one partition that holds that customer's data. **Fast, and cheap in RUs.**
  - `GetByStatusAsync` has no partition key to give Cosmos (status isn't part of the key), so
    Cosmos has to check *every* partition and merge the results. **Works, but slower and more
    expensive as the container grows.**

The takeaway: in Cosmos DB, your partition key choice is one of the most important design
decisions you make, because it decides which queries stay fast as your data grows and which ones
don't. Compare the two controller endpoints (`by-customer` vs `by-status`) to feel the difference
in how each query is built.

## Project layout

```
Controllers/   -> HTTP endpoints (thin, no logic)
Services/      -> business logic (calculating totals, mapping to DTOs)
Repositories/  -> all EF Core / database code lives here
Data/          -> the DbContext and model configuration, including the partition key
Models/        -> EF Core entities (Order maps to a Cosmos document)
DTOs/          -> request/response shapes returned by the API
```

## Prerequisites

1. **.NET 10 SDK** installed.
2. **Azure Cosmos DB Emulator**, installed natively on **Windows** (no Docker needed):
   - Download: https://learn.microsoft.com/azure/cosmos-db/emulator
   - Install and run it - it starts a local endpoint at `https://localhost:8081`.
   - **Heads up:** the native, Docker-free emulator is a Windows-only installer. If you are
     developing on Linux or macOS, the emulator itself requires Docker (there's a newer
     "vNext" Linux/macOS Docker image), or you can point this project at a real Azure Cosmos DB
     account instead by supplying `Cosmos__AccountEndpoint` and `Cosmos__AccountKey` at runtime.
3. The emulator's TLS certificate needs to be trusted by your machine the first time - the
   emulator's own UI has a link to install it. Without this, HTTPS calls to `localhost:8081` will
   fail with a certificate error.

## Configure the connection

`appsettings.json` points at the emulator endpoint but intentionally contains no key. Supply the
emulator's documented key or a real account key through user secrets:

```powershell
dotnet user-secrets set "Cosmos:AccountKey" "<your-emulator-or-account-key>"
```

## Run it

```
cd src/OrderApi.Cosmos
dotnet restore
dotnet run
```

On first run (in the `Development` environment), the app calls `Database.EnsureCreated()`, which
creates the Cosmos database and the `orders` container - including the partition key definition -
straight from the C# model.

Then open `OrderApi.Cosmos.http` in VS Code (with the "REST Client" extension) or Visual Studio,
or import it into Postman, and try the requests. Notice that almost every request needs a
`customerId`, because that's the partition key - this is intentional, and mirrors how you'd design
a real Cosmos-backed API.

## A note on versions

NuGet package versions for .NET 10 / EF Core 10 are still moving fairly often as of mid-2026.
The versions pinned in the `.csproj` were current at the time this project was generated. Run
`dotnet list package --outdated` before you build on top of this to check for newer patches.

## Verification note

This project is included in the repository-wide restore, warning-free Release build, dependency
audit, and architecture contract tests. Cosmos runtime behavior remains opt-in and requires the
emulator or an Azure Cosmos DB account.
