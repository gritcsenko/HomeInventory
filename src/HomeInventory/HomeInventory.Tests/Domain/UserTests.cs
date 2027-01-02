using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Events;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public sealed class UserTests() : BaseTest<UserTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void OnUserCreated_Should_AddEventWithIdAndEmail()
    {
        Given
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, sut => sut.OnUserCreated(IdSuppliers.Ulid, DateTime));

        then
            .EnsureThat(sutVar, sut =>
            {
                var domainEvent = sut.GetDomainEvents().Should().ContainSingle()
                    .Which.Should().BeOfType<UserCreatedDomainEvent>().Subject;
                domainEvent.UserId.Should().Be(sut.Id);
                domainEvent.Email.Should().Be(sut.Email);
                domainEvent.CreatedOn.Should().Be(DateTime.GetUtcNow());
            });
    }
}

public sealed class UserTestsGivenContext : GivenContext<UserTestsGivenContext, User>
{
    public UserTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<UserId>();

    protected override User CreateSut() => Create<User>();
}
