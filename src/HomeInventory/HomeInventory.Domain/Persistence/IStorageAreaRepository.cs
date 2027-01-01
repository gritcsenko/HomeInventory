using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Persistence;

public interface IStorageAreaRepository
{
    Task AddAsync(StorageArea area, CancellationToken cancellationToken = default);

    Task UpdateAsync(StorageArea area, CancellationToken cancellationToken = default);

    IAsyncEnumerable<StorageArea> GetAllAsync();

    Task<Optional<StorageArea>> FindByIdAsync(StorageAreaId id, CancellationToken cancellationToken = default);
}
