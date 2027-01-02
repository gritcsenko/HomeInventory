using HomeInventory.Domain.StorageManagement.Aggregates;

namespace HomeInventory.Application.StorageManagement.Interfaces.Queries;

public sealed record AreasResult(IReadOnlyCollection<StorageArea> Areas);
