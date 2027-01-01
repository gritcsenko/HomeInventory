using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Aggregates;

public class Product(ProductId id) : AggregateRoot<Product, ProductId>(id)
{
    public required string Name { get; init; }
}
