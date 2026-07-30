namespace OrderApi.MySql.Models;

// Not an EF-tracked entity - this is a plain projection populated by a raw SQL query
// (see Repositories/OrderRepository.cs, SearchByNotesRankedAsync) that asks MySQL for a
// MATCH ... AGAINST relevance score directly, something LINQ has no way to express.
public record NotesSearchResult(Guid Id, string Notes, double Relevance);
