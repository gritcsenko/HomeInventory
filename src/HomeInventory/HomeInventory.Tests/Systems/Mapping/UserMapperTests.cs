using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.UserManagement.Models;

namespace HomeInventory.Tests.Systems.Mapping;

[UnitTest]
public sealed class UserMapperTests() : BaseTest<UserMapperTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void ToPersistent_Should_CreateModelWithCreationTimeOfExistingModel()
    {
        Given
            .New<User>(out var userVar)
            .New<UserModel>(out var existingVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, userVar, existingVar, static (sut, user, existing) => sut.ToPersistent(user, existing));

        then
            .Result(userVar, existingVar, (actual, user, existing) =>
            {
                actual.Should().NotBeSameAs(existing);
                actual.Id.Should().Be(user.Id);
                actual.Email.Should().Be(user.Email.Value);
                actual.PasswordHash.Should().Be(user.PasswordHash);
                actual.CreatedOn.Should().Be(existing.CreatedOn);
                actual.ModifiedOn.Should().Be(DateTime.GetUtcNow());
            });
    }
}

public sealed class UserMapperTestsGivenContext : GivenContext<UserMapperTestsGivenContext>
{
    public UserMapperTestsGivenContext(BaseTest test)
        : base(test)
    {
        test.Fixture.CustomizeId<UserId>();
        test.Fixture.CustomizeEmail();
    }

    internal UserMapperTestsGivenContext Sut(out IVariable<UserMapper> sut) => New(out sut, () => new(DateTime));
}
