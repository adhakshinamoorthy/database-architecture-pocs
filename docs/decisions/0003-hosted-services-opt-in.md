# ADR 0003: Keep hosted services outside the default local stack

- Status: Accepted
- Date: 2026-07-30

## Context

Cosmos DB emulation varies by host platform, while the Supabase example depends on hosted identity and RLS behavior that a plain PostgreSQL container does not reproduce fully.

## Decision

Keep PostgreSQL, MongoDB, SQL Server, and MySQL in the default Compose stack. Document Cosmos DB and Supabase as opt-in integration environments.

## Consequences

- The default local setup remains portable and reasonably lightweight.
- Cloud-specific validation is explicit instead of silently mocked.
- Contributors need separate setup for the two hosted-service scenarios.
