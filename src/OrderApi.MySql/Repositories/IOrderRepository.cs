using OrderApi.MySql.Models;

namespace OrderApi.MySql.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Order>> GetAllAsync(CancellationToken ct = default);

    // DB-specific teaching points: MySQL full-text search over the Notes column.
    Task<List<Order>> SearchByNotesAsync(string searchTerm, CancellationToken ct = default);
    Task<List<NotesSearchResult>> SearchByNotesRankedAsync(string searchTerm, CancellationToken ct = default);

    Task AddAsync(Order order, CancellationToken ct = default);
    void Remove(Order order);
    Task<bool> SaveChangesAsync(CancellationToken ct = default);
}
