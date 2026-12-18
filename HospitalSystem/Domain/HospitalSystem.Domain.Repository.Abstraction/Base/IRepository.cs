using Hospital.Domain.Base;

namespace Hospital.Domain.Repositories;

public interface IRepository<TEntity, TId>
    where TEntity : Entity<TId>
    where TId : struct, IEquatable<TId>
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct, bool asNoTracking = false);
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken ct, bool asNoTracking = false);
    Task AddAsync(TEntity entity, CancellationToken ct);
    Task UpdateAsync(TEntity entity, CancellationToken ct);
    Task DeleteAsync(TEntity entity, CancellationToken ct);
    Task DeleteByIdAsync(TId id, CancellationToken ct);
    Task<bool> ExistsAsync(TId id, CancellationToken ct);
}