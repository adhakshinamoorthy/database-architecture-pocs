# ADR 0002: Use native database capabilities deliberately

- Status: Accepted
- Date: 2026-07-30

## Context

Restricting every implementation to the smallest common EF Core feature set would hide the reasons architects choose different databases.

## Decision

Demonstrate one meaningful native capability per provider, including JSONB/GIN, partition keys, temporal tables, FULLTEXT, and row-level security. Keep raw SQL small, documented, parameterized where input is involved, and located near the persistence boundary.

## Consequences

- The samples expose real platform differentiation.
- Portability decreases where native features are used.
- Provider upgrades and database-version compatibility require explicit testing.
- Production use should move schema-changing SQL into reviewed migrations.
