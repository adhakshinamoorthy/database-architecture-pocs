using MongoDB.Bson;
using OrderApi.Mongo.Models;

namespace OrderApi.Mongo.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(ObjectId id, CancellationToken ct = default);
    Task<List<Order>> GetAllAsync(CancellationToken ct = default);

    // DB-specific teaching point: search orders by a value nested inside their embedded Items array.
    Task<List<Order>> GetByProductNameAsync(string productName, CancellationToken ct = default);

    Task AddAsync(Order order, CancellationToken ct = default);
    void Remove(Order order);
    Task<bool> SaveChangesAsync(CancellationToken ct = default);
}
