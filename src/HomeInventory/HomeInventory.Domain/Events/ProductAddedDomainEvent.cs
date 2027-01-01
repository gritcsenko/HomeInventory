using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Events;

public sealed record ProductAddedDomainEvent : DomainEvent
{
    public ProductAddedDomainEvent(IIdSupplier<Ulid> supplier, TimeProvider dateTimeService, Product product)
        : base(supplier, dateTimeService) =>
        Product = product;

    public Product Product { get; }
}
