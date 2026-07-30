# Verification

## Automated checks

The publication workflow runs these checks against the complete six-provider solution:

```powershell
dotnet build DatabaseArchitecturePocs.slnx --configuration Release
dotnet test DatabaseArchitecturePocs.slnx --configuration Release --no-build
dotnet format DatabaseArchitecturePocs.slnx --verify-no-changes
dotnet list DatabaseArchitecturePocs.slnx package --vulnerable --include-transitive
docker compose config
```

The architecture tests verify that all six provider assemblies exist, preserve the intended controller/service/repository/`DbContext` shape, and expose the same order-status contract.

## Latest local verification

Verified on 2026-07-30 with .NET SDK 10.0.302 and Docker Server 29.6.2:

- Release build: passed with 0 warnings and 0 errors
- Architecture consistency tests: 3 passed, 0 failed
- `dotnet format --verify-no-changes`: passed
- NuGet direct and transitive vulnerability audit: no known vulnerable packages
- Docker Compose configuration: parsed successfully
- Local Markdown links: all resolved
- Secret review: only documented placeholders and environment-variable names were present

The first-time four-image Compose startup did not complete within the bounded five-minute pull window and created no containers. Database-backed API smoke tests were therefore not executed in this verification run; runtime status remains explicitly unverified.

## Runtime scope

| Environment | Default automation | Reason |
| --- | --- | --- |
| PostgreSQL | Local Compose dependency | Portable container image |
| MongoDB | Local Compose dependency | Portable container image |
| SQL Server | Local Compose dependency | Portable Linux container image |
| MySQL | Local Compose dependency | Portable container image |
| Cosmos DB | Opt-in | Emulator availability and platform requirements differ |
| Supabase | Opt-in | Requires a hosted project or the separate Supabase local stack |

Compilation and structural tests do not prove production performance, backup recovery, failover behavior, or cloud cost. Those require environment-specific acceptance tests.
