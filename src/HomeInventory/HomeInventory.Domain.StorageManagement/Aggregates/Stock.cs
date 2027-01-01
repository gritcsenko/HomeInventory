using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Domain.StorageManagement.Aggregates;

public class Stock
{
    public IReadOnlyCollection<Product> Products { get; init; } = [];
}
