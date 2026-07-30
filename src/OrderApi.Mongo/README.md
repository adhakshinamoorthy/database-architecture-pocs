# OrderApi.Mongo

A small Order API that stores data in MongoDB, using EF Core (the official MongoDB EF Core
provider). This project is here to help you learn MongoDB, not to be a finished product.

## What this project teaches

MongoDB is a **document database**. Instead of splitting an order across two tables like
PostgreSQL does, one `Order` document holds everything about that order, including its list of
items, in a single JSON-like (BSON) document.

The Mongo-only feature this project shows off is **embedded documents**:

- `Order.Items` is a plain `List<OrderItem>` in C#.
- `Data/MongoOrderDbContext.cs` configures it with `entity.OwnsMany(o => o.Items)`, which tells
  EF Core to store the items as a nested array *inside* the order document, not in a separate
  collection.
- Reading one order - items and all - is always a single document fetch. There is no join,
  because there is nothing to join.
- The `GET /api/orders/search?productName=...` endpoint queries *inside* that nested array. Look
  at `Repositories/OrderRepository.cs` (`GetByProductNameAsync`) to see how a normal-looking LINQ
  `Where(o => o.Items.Any(...))` gets translated into a query against the embedded array.

The takeaway: when your data is naturally "one parent with a list of children that are always
read and written together" (like an order and its items), embedding it as one document can be
simpler and faster than a relational join - you trade the flexibility of independently
querying/updating items for the speed of always reading everything in one go.

## Project layout

```
Controllers/   -> HTTP endpoints (thin, no logic)
Services/      -> business logic (calculating totals, mapping to DTOs)
Repositories/  -> all EF Core / database code lives here
Data/          -> the DbContext and model configuration
Models/        -> EF Core entities (Order maps to a MongoDB document)
DTOs/          -> request/response shapes returned by the API
```

## Prerequisites

1. **.NET 10 SDK** installed.
2. **MongoDB Community Server** installed locally and running (no Docker needed).
   - Download: https://www.mongodb.com/try/download/community
   - On Windows, install it as a service so it starts automatically, or start it manually with
     `mongod`.
3. No database or collection needs to be created ahead of time - see below.

## Configure the connection string

The committed configuration targets MongoDB on `localhost:27017`. When using the repository
Compose stack, override it with `ConnectionStrings__Mongo=mongodb://localhost:57017`.

## Run it

```
cd src/OrderApi.Mongo
dotnet restore
dotnet run
```

Unlike the Postgres project, there is no `EnsureCreated()` step. MongoDB creates the `orders`
collection automatically the moment the first document is written to it - that is one of the
biggest everyday differences from a relational database, where the schema has to exist first.

Then open `OrderApi.Mongo.http` in VS Code (with the "REST Client" extension) or Visual Studio,
or import it into Postman, and try the requests.

## A note on the MongoDB EF Core provider

The official MongoDB EF Core provider is newer than the SQL Server/Postgres providers and does
not (yet) support every EF Core feature - for example, it does not support relational-style
Migrations, because there's no fixed schema to migrate. It is best thought of as "enough EF Core
to feel familiar," backed by the full `MongoDB.Driver` underneath if you ever need to drop down
to raw driver code for something the EF provider does not cover.

## A note on versions

NuGet package versions for .NET 10 / EF Core 10 are still moving fairly often as of mid-2026.
The versions pinned in the `.csproj` were current at the time this project was generated. Run
`dotnet list package --outdated` before you build on top of this to check for newer patches.

## Verification note

This project is included in the repository-wide restore, warning-free Release build, dependency
audit, and architecture contract tests. Database runtime behavior still requires MongoDB and
should be verified for the target environment.
