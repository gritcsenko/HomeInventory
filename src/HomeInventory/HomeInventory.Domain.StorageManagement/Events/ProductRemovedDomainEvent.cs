using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Domain.StorageManagement.Events;

public sealed record ProductRemovedDomainEvent(Ulid Id, DateTimeOffset CreatedOn, Product Product) : DomainEvent(Id, CreatedOn)
{
    internal ProductRemovedDomainEvent(IIdSupplier<Ulid> supplier, TimeProvider dateTimeService, Product product)
        : this(supplier.Supply(), dateTimeService.GetUtcNow(), product)
    {
    }
}
