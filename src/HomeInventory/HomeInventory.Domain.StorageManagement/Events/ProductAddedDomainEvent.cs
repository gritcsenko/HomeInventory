using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.StorageManagement.Events;

public sealed record ProductAddedDomainEvent(Ulid Id, DateTimeOffset CreatedOn, StorageAreaId StorageAreaId, Product Product) : DomainEvent(Id, CreatedOn)
{
    internal ProductAddedDomainEvent(IIdSupplier<Ulid> supplier, TimeProvider dateTimeService, StorageArea area, Product product)
        : this(supplier.Supply(), dateTimeService.GetUtcNow(), area.Id, product)
    {
    }
}
