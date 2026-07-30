# Database Architecture POCs

An implementation-backed comparison of six database approaches for the same .NET 10 order-management workload. The repository keeps the API layers and domain intent consistent so database modeling, query, consistency, security, and operational trade-offs are easy to inspect.

This is an architecture learning portfolio, not a claim that one database is universally best.

## What this demonstrates

- Selecting data stores from workload characteristics instead of product popularity
- Relational, document, partitioned, temporal, full-text, and row-level-security patterns
- Knowing when EF Core abstractions are sufficient and when native database features are justified
- Keeping security, operability, failure modes, and migration strategy visible in technical decisions
- Maintaining a comparable layered API shape across different persistence technologies

## Implementations

| Project | Database | Architecture evidence |
| --- | --- | --- |
| [OrderApi.Postgres](src/OrderApi.Postgres/README.md) | PostgreSQL | Relational aggregate, `jsonb` extension data, and GIN indexing |
| [OrderApi.Mongo](src/OrderApi.Mongo/README.md) | MongoDB | Embedded document aggregate and document-oriented queries |
| [OrderApi.Cosmos](src/OrderApi.Cosmos/README.md) | Azure Cosmos DB | Partition-key design and cross-partition query implications |
| [OrderApi.Mssql](src/OrderApi.Mssql/README.md) | SQL Server | System-versioned temporal tables and point-in-time history |
| [OrderApi.MySql](src/OrderApi.MySql/README.md) | MySQL | Native full-text indexing and relevance-ranked search |
| [OrderApi.Supabase](src/OrderApi.Supabase/README.md) | Supabase PostgreSQL | Database-enforced row-level security for tenant isolation |

## Side-by-side view

| Concern | PostgreSQL | MongoDB | Cosmos DB | SQL Server | MySQL | Supabase |
| --- | --- | --- | --- | --- | --- | --- |
| Primary model | Relational + JSON | Document | Partitioned document | Relational | Relational | Managed PostgreSQL |
| Order items | Child table | Embedded | Embedded | Child table | Child table | Child table |
| Highlight | JSONB + GIN | Aggregate document | Partition key | Temporal history | Full-text search | Row-level security |
| Transaction scope | Database transaction | Document/transaction | Logical partition | Database transaction | Database transaction | Database transaction |
| Main scaling lever | Indexing/read replicas | Sharding | Partition distribution | Indexing/read scale | Indexing/read replicas | Managed Postgres capacity |
| Key risk | Flexible JSON misuse | Unbounded documents | Poor partition key | Temporal data growth | Provider maturity | RLS policy/configuration errors |

For selection guidance, see the [database decision matrix](docs/database-decision-matrix.md). For the system shape and request flows, see [architecture](docs/architecture.md).

## Repository structure

```text
src/                         Six standalone ASP.NET Core APIs
tests/                       Cross-provider architecture contract tests
docs/                        Architecture, trade-offs, ADRs, and verification
.github/workflows/           Build, test, formatting, and vulnerability gates
compose.yaml                 Local PostgreSQL, MongoDB, SQL Server, and MySQL
DatabaseArchitecturePocs.slnx
```

Each API follows the same intentional layers:

```text
Controller -> Service -> Repository -> EF Core provider -> Database
```

## Quick start

Prerequisites:

- .NET 10 SDK
- Docker Desktop for the four local database containers
- Azure Cosmos DB Emulator for the Cosmos project
- A Supabase project for the hosted RLS example

Copy `.env.example` to `.env`, replace the local-only password placeholders, and start the local databases:

```powershell
docker compose up -d
```

Set the connection string for the API you want to run. For example:

```powershell
$env:ConnectionStrings__Postgres = "Host=localhost;Port=55432;Database=orderdb_postgres;Username=postgres;Password=<your-local-password>"
dotnet run --project src/OrderApi.Postgres
```

Configuration can also be stored with `dotnet user-secrets`. No deployable credentials are committed to this repository.

## Build and test

```powershell
dotnet restore DatabaseArchitecturePocs.slnx
dotnet build DatabaseArchitecturePocs.slnx --configuration Release --no-restore
dotnet test DatabaseArchitecturePocs.slnx --configuration Release --no-build
dotnet format DatabaseArchitecturePocs.slnx --verify-no-changes
dotnet list DatabaseArchitecturePocs.slnx package --vulnerable --include-transitive
```

Warnings and NuGet vulnerability findings fail the build. See [verification evidence](docs/verification.md) for the latest executed checks and remaining runtime boundaries.

## Deliberate limitations

- These are focused POCs, so authentication, rate limiting, production telemetry, and deployment infrastructure are not duplicated six times.
- `EnsureCreated` is used for developer convenience. Production systems should use reviewed migrations and controlled deployment steps.
- Cosmos DB and Supabase require separate opt-in environments and are not part of the default Docker Compose stack.
- The samples demonstrate architectural differences; they are not performance benchmarks. Benchmark claims require controlled datasets, load profiles, and repeatable infrastructure.

## Architecture decisions

- [ADR 0001: Compare databases with a consistent workload](docs/decisions/0001-consistent-workload.md)
- [ADR 0002: Use native database capabilities deliberately](docs/decisions/0002-native-database-capabilities.md)
- [ADR 0003: Keep hosted services outside the default local stack](docs/decisions/0003-hosted-services-opt-in.md)

## License and security

Licensed under the [MIT License](LICENSE). Please report security concerns according to [SECURITY.md](SECURITY.md).
