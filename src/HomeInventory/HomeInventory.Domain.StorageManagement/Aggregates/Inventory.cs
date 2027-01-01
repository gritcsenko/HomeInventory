using HomeInventory.Domain.StorageManagement.Entities;

namespace HomeInventory.Domain.StorageManagement.Aggregates;

public class Inventory : Stock
{
    public IReadOnlyCollection<Material> Materials { get; init; } = [];
}

