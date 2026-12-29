using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Events;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public sealed class UserTests : BaseTest
{
    public UserTests() => Fixture.CustomizeId<UserId>();

    [Fact]
    public void OnUserCreated_Should_AddEventWithIdAndEmail()
    {
        var sut = Fixture.Create<User>();

        sut.OnUserCreated(IdSuppliers.Ulid, DateTime);

        var domainEvent = sut.GetDomainEvents().Should().ContainSingle()
            .Which.Should().BeOfType<UserCreatedDomainEvent>().Subject;
        domainEvent.UserId.Should().Be(sut.Id);
        domainEvent.Email.Should().Be(sut.Email);
        domainEvent.CreatedOn.Should().Be(DateTime.GetUtcNow());
    }
}
