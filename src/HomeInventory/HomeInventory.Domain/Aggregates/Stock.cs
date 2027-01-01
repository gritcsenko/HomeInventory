using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Aggregates;

public class Stock
{
    public IReadOnlyCollection<Product> Products { get; init; } = [];
}
