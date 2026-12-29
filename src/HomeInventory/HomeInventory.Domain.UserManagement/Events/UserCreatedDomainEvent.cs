using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Domain.UserManagement.Events;

public sealed record UserCreatedDomainEvent(Ulid Id, DateTimeOffset CreatedOn, UserId UserId, Email Email) : DomainEvent(Id, CreatedOn);
