using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.UserManagement.Models;
using HomeInventory.Infrastructure.UserManagement.Specifications;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class UserHasEmailSpecificationTests() : BaseTest<UserHasEmailSpecificationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void IsSatisfiedBy_Should_SelectOnlyMatchingUser()
    {
        Given
            .New<UserModel>(out var userVar)
            .New<UserModel>(out var otherVar)
            .New(out var usersVar, userVar, otherVar, static (user, other) => new[] { user, other })
            .New(out var emailVar, userVar, static user => user.Email)
            .Sut(out var sutVar, emailVar);

        var then = When
            .Invoked(sutVar, usersVar, static (sut, users) => users.Where(sut.IsSatisfiedBy));

        then
            .Result(userVar, static (actual, user) => actual.Should().ContainSingle().Which.Should().BeSameAs(user));
    }

    [Fact]
    public void Should_SatisfyWithCorrectEmail()
    {
        Given
            .New<UserModel>(out var userVar)
            .New(out var queryVar, userVar, static user => new[] { user }.AsQueryable())
            .New(out var emailVar, userVar, static user => user.Email)
            .Sut(out var sutVar, emailVar);

        var then = When
            .Invoked(sutVar, queryVar, static (sut, query) => SpecificationEvaluator.Default.GetQuery(query, sut));

        then
            .Result(userVar, static (actual, user) => actual.Should().ContainSingle().Which.Should().BeSameAs(user));
    }

    [Fact]
    public void Should_NotSatisfyWithWrongEmail()
    {
        Given
            .New<UserModel[]>(out var usersVar)
            .New(out var queryVar, usersVar, static users => users.AsQueryable())
            .New<string>(out var emailVar)
            .Sut(out var sutVar, emailVar);

        var then = When
            .Invoked(sutVar, queryVar, static (sut, query) => SpecificationEvaluator.Default.GetQuery(query, sut));

        then
            .Result(static actual => actual.Should().BeEmpty());
    }

    [Fact]
    public async Task ExecuteAsync_Should_SatisfyWithCorrectEmail()
    {
        await Given
            .Database(out var databaseVar)
            .New<UserModel>(out var userVar)
            .New(out var emailVar, userVar, static user => user.Email)
            .Sut(out var sutVar, emailVar)
            .SaveAsync(userVar);

        var then = await When
            .InvokedAsync(sutVar, databaseVar, static async (sut, database, t) => (await sut.ExecuteAsync(database, t)).NoneIfNull());

        then
            .Result(userVar, static (actual, user) => actual.Should().BeSome().Which.Should().BeSameAs(user));
    }

    [Fact]
    public async Task ExecuteAsync_Should_NotSatisfyWithWrongEmail()
    {
        await Given
            .Database(out var databaseVar)
            .New<UserModel>(out var userVar)
            .New<string>(out var emailVar)
            .Sut(out var sutVar, emailVar)
            .SaveAsync(userVar);

        var then = await When
            .InvokedAsync(sutVar, databaseVar, static async (sut, database, t) => (await sut.ExecuteAsync(database, t)).NoneIfNull());

        then
            .Result(static actual => actual.Should().BeNone());
    }
}

public sealed class UserHasEmailSpecificationTestsGivenContext : BaseDatabaseContextTestGivenContext<UserHasEmailSpecificationTestsGivenContext>
{
    public UserHasEmailSpecificationTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<UserId>();

    internal UserHasEmailSpecificationTestsGivenContext Sut(out IVariable<UserHasEmailSpecification> sut, IVariable<string> email) =>
        New(out sut, email, static value => new(new(value)));
}
