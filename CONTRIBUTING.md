# Contributing

## Local workflow

1. Create a focused branch.
2. Keep provider-specific behavior inside that provider's project.
3. Preserve the comparable controller/service/repository/`DbContext` shape unless an ADR explains the change.
4. Add or update tests and documentation with the implementation.
5. Run the validation commands from the root README.

## Pull requests

Explain the workload need, the database-specific decision, trade-offs, operational impact, and verification performed. Do not include secrets, generated build outputs, or environment-specific configuration.
