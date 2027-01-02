using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Domain.StorageManagement.Persistence;

public interface IStorageAreaRepository
{
    Task AddAsync(StorageArea area, CancellationToken cancellationToken = default);

    Task UpdateAsync(StorageArea area, CancellationToken cancellationToken = default);

    IAsyncEnumerable<StorageArea> GetAllAsync();

    Task<Optional<StorageArea>> FindByIdAsync(StorageAreaId id, CancellationToken cancellationToken = default);
}
