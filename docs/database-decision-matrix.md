# Database decision matrix

Use this as a conversation framework, not an automatic scoring algorithm. Regulatory constraints, team capability, existing platform investment, and measured workload behavior can override a generic recommendation.

| Workload signal | Strong candidate | Why | Validate before committing |
| --- | --- | --- | --- |
| Relational integrity plus selective flexible metadata | PostgreSQL | Transactions, joins, and JSONB coexist in one engine | JSON growth, GIN write cost, query plans |
| Aggregate is usually read and written as one document | MongoDB | Embedded items avoid joins and align storage with the aggregate | Document growth, multi-document transactions, shard key |
| Globally distributed high-volume document traffic | Cosmos DB | Managed distribution and partition-scaled throughput | Partition cardinality, hot partitions, request-unit cost |
| Auditable point-in-time relational history | SQL Server | Temporal tables provide database-managed row versions | Retention, history indexing, storage growth |
| Relational workload with native relevance-ranked text search | MySQL | FULLTEXT supports database-local search for bounded needs | Language/tokenization behavior, search scale, provider maturity |
| Managed PostgreSQL with database-enforced tenant boundaries | Supabase | PostgreSQL RLS can enforce access close to the data | Policy tests, connection role, pooling mode, bypass privileges |

## Cross-cutting questions

1. What is the aggregate and transaction boundary?
2. Which query patterns dominate, and which are latency-sensitive?
3. How will the chosen key distribute load?
4. What consistency guarantees does the business require?
5. What are the backup, restore, retention, and residency obligations?
6. Which failure modes can the team operate at 02:00?
7. What evidence would trigger a design review or migration?

## Anti-patterns highlighted by the POCs

- Choosing a document database while retaining relational access patterns
- Using a low-cardinality Cosmos partition key that creates hot partitions
- Treating JSON columns as a reason to stop governing schema
- Enabling temporal history without retention and capacity planning
- Assuming database full-text search replaces a dedicated search platform at every scale
- Treating RLS as sufficient without testing roles, policies, and privileged connections
