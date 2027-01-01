using HomeInventory.Domain.Aggregates;

namespace HomeInventory.Domain.Persistence;

public interface IStorageAreaRepository
{
    Task AddAsync(StorageArea area, CancellationToken cancellationToken = default);

    IAsyncEnumerable<StorageArea> GetAllAsync();
}
