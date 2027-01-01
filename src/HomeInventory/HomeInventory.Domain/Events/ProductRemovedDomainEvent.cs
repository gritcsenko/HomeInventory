using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Events;

public sealed record ProductRemovedDomainEvent(Ulid Id, DateTimeOffset CreatedOn, StorageAreaId StorageAreaId, Product Product) : DomainEvent(Id, CreatedOn)
{
    internal ProductRemovedDomainEvent(IIdSupplier<Ulid> supplier, TimeProvider dateTimeService, StorageArea area, Product product)
        : this(supplier.Supply(), dateTimeService.GetUtcNow(), area.Id, product)
    {
    }
}
