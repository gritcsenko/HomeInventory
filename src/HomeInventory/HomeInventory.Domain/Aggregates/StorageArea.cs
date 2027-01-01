using HomeInventory.Domain.Errors;
using HomeInventory.Domain.Events;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Aggregates;

public class StorageArea(StorageAreaId id) : AggregateRoot<StorageArea, StorageAreaId>(id)
{
    private readonly List<Product> _products = [];

    public required StorageAreaName Name { get; init; }

    public IReadOnlyCollection<Product> Products
    {
        get => _products.AsReadOnly();
        init => _products = [.. value];
    }

    public Optional<DuplicateProductError> Add(IIdSupplier<Ulid> supplier, TimeProvider timeProvider, Product item)
    {
        if (_products.Contains(item))
        {
            return new DuplicateProductError(item);
        }

        _products.Add(item);
        AddDomainEvent(new ProductAddedDomainEvent(supplier, timeProvider, this, item));
        return None.Default;
    }

    public Optional<NotFoundError> Remove(IIdSupplier<Ulid> supplier, TimeProvider timeProvider, Product item)
    {
        if (!_products.Remove(item))
        {
            return new NotFoundError($"Product {item.Name} not found");
        }

        AddDomainEvent(new ProductRemovedDomainEvent(supplier, timeProvider, this, item));
        return None.Default;
    }
}
