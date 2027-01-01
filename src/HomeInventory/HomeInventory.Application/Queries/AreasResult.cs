using HomeInventory.Domain.Aggregates;

namespace HomeInventory.Application.Queries;

public sealed record AreasResult(IReadOnlyCollection<StorageArea> Areas);
