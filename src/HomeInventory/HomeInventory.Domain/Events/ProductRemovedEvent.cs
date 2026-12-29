using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Events;

public sealed record ProductRemovedEvent(Ulid Id, DateTimeOffset CreatedOn, ProductId ProductId, string Name) : DomainEvent(Id, CreatedOn);
