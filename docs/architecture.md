# Architecture

## Comparable request path

Every implementation preserves the same application boundary. The persistence adapter and data model are the deliberate variables.

```mermaid
flowchart LR
    Client["API client"] --> Controller["Orders controller"]
    Controller --> Service["Order service"]
    Service --> Repository["Provider-specific repository"]
    Repository --> EF["EF Core provider"]
    EF --> Database[("Selected database")]
```

This isolates comparison noise: endpoint orchestration and total calculation remain in the same layers while provider-specific query and mapping behavior stays in the repository and `DbContext`.

## Provider deployment view

```mermaid
flowchart TB
    subgraph Application["ASP.NET Core APIs"]
        PGAPI["PostgreSQL API"]
        MongoAPI["MongoDB API"]
        CosmosAPI["Cosmos DB API"]
        SqlAPI["SQL Server API"]
        MySqlAPI["MySQL API"]
        SupabaseAPI["Supabase API"]
    end

    PGAPI --> PG[("PostgreSQL")]
    MongoAPI --> Mongo[("MongoDB")]
    CosmosAPI --> Cosmos[("Azure Cosmos DB")]
    SqlAPI --> Sql[("SQL Server")]
    MySqlAPI --> MySql[("MySQL")]
    SupabaseAPI --> Supabase[("Supabase PostgreSQL")]
```

## Architectural boundaries

- Controllers own HTTP semantics only.
- Services own business calculations and DTO mapping.
- Repositories own query shape, tracking behavior, and provider-specific access.
- `DbContext` classes own persistence mapping, indexes, partition keys, and native feature configuration.
- Configuration is supplied at runtime through environment variables or user secrets.

## Production evolution

A production implementation would normally select one primary store for a bounded context, then add migration automation, authentication and authorization, OpenTelemetry, health checks, retry policies, backup/restore validation, and service-level objectives. Running all six APIs is for comparison, not a recommended production topology.
