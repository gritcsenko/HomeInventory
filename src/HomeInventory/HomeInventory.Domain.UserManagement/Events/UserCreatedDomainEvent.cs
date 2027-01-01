using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Domain.UserManagement.Events;

public sealed record UserCreatedDomainEvent(Ulid Id, DateTimeOffset CreatedOn, UserId UserId, Email Email) : DomainEvent(Id, CreatedOn)
{
    internal UserCreatedDomainEvent(IIdSupplier<Ulid> supplier, TimeProvider dateTimeService, User user)
        : this(supplier.Supply(), dateTimeService.GetUtcNow(), user.Id, user.Email)
    {
    }
}
