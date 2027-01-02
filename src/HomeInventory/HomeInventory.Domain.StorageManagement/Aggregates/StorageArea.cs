using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.Errors;
using HomeInventory.Domain.StorageManagement.Events;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.StorageManagement.Aggregates;

public class StorageArea(StorageAreaId id) : AggregateRoot<StorageArea, StorageAreaId>(id)
{
    private readonly List<ProductAmount> _products = [];

    public required StorageAreaName Name { get; init; }

    public IReadOnlyCollection<ProductAmount> Products
    {
        get => _products.AsReadOnly();
        init => _products = [.. value];
    }

    public Optional<Error> Add(IIdSupplier<Ulid> supplier, TimeProvider timeProvider, Product item, Amount amount)
    {
        if (amount.Unit.Measurement == MeasurementType.Temperature)
        {
            return new ValidationError($"{item.Name} cannot be stored in {amount.Unit.Name}", amount);
        }

        if (_products.Exists(x => x.Product == item))
        {
            return new DuplicateProductError(item);
        }

        _products.Add(new(item, amount));
        AddDomainEvent(new ProductAddedDomainEvent(supplier, timeProvider, this, item));
        return None.Default;
    }

    public Optional<NotFoundError> Remove(IIdSupplier<Ulid> supplier, TimeProvider timeProvider, Product item)
    {
        if (_products.RemoveAll(x => x.Product == item) == 0)
        {
            return new NotFoundError($"Product {item.Name} not found");
        }

        AddDomainEvent(new ProductRemovedDomainEvent(supplier, timeProvider, this, item));
        return None.Default;
    }
}
