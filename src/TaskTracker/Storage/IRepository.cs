namespace TaskTracker.Storage;

using TaskTracker.Models;

public interface IRepository<T> where T : class, IEntity
{
    /*asynchronne metody rozhrania IRepository*/
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(T item, CancellationToken ct = default);
    Task UpdateAsync(T item, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

}