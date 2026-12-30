using HomeInventory.Application.Framework;
using HomeInventory.Domain.Primitives;

namespace HomeInventory.Tests.Application;

[UnitTest]
public sealed class DomainEventNotificationTests
{
    [Fact]
    public void Create_ShouldReturnNotificationOfEventType()
    {
        IDomainEvent expected = new TestDomainEvent(Ulid.NewUlid(), DateTimeOffset.UnixEpoch);

        var actual = DomainEventNotification.Create(expected);

        actual.Should().BeOfType<DomainEventNotification<TestDomainEvent>>()
            .Which.DomainEvent.Should().BeSameAs(expected);
        actual.DomainEvent.Should().BeSameAs(expected);
    }

    private sealed record TestDomainEvent(Ulid Id, DateTimeOffset CreatedOn) : IDomainEvent;
}
