# ADR 0001: Compare databases with a consistent workload

- Status: Accepted
- Date: 2026-07-30

## Context

Database comparisons become misleading when every sample uses a different domain, API shape, or business rule.

## Decision

Use the same order-management intent and the same controller, service, repository, model, and DTO layers across all six implementations. Allow differences only where a database requires a different identity, relationship, query, or partitioning model.

## Consequences

- Provider-specific behavior is easier to locate and discuss.
- Cross-provider architecture tests can guard the comparison shape.
- Some duplication is intentional and should not be abstracted into a shared persistence library.
- This is a qualitative architecture comparison, not a performance benchmark.
