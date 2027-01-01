using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;

namespace HomeInventory.Domain.Events;

public sealed record ProductRemovedDomainEvent : DomainEvent
{
    public ProductRemovedDomainEvent(IIdSupplier<Ulid> supplier, TimeProvider dateTimeService, Product product)
        : base(supplier, dateTimeService) =>
        Product = product;

    public Product Product { get; }
}
