using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.Framework.Specifications;
using HomeInventory.Infrastructure.UserManagement.Models;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ByIdFilterSpecificationTests() : BaseTest<ByIdFilterSpecificationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void IsSatisfiedBy_Should_SelectOnlyMatchingUser()
    {
        Given
            .New<UserModel>(out var userVar)
            .New<UserModel>(out var otherVar)
            .New(out var usersVar, userVar, otherVar, static (user, other) => new[] { user, other })
            .New(out var idVar, userVar, static user => user.Id)
            .Sut(out var sutVar, idVar);

        var then = When
            .Invoked(sutVar, usersVar, static (sut, users) => users.Where(sut.IsSatisfiedBy));

        then
            .Result(userVar, static (actual, user) => actual.Should().ContainSingle().Which.Should().BeSameAs(user));
    }

    [Fact]
    public void Should_SatisfyWithCorrectId()
    {
        Given
            .New<UserModel>(out var userVar)
            .New(out var queryVar, userVar, static user => new[] { user }.AsQueryable())
            .New(out var idVar, userVar, static user => user.Id)
            .Sut(out var sutVar, idVar);

        var then = When
            .Invoked(sutVar, queryVar, static (sut, query) => SpecificationEvaluator.Default.GetQuery(query, sut));

        then
            .Result(userVar, static (actual, user) => actual.Should().ContainSingle().Which.Should().BeSameAs(user));
    }

    [Fact]
    public void Should_NotSatisfyWithWrongId()
    {
        Given
            .New<UserModel>(out var userVar)
            .New(out var queryVar, userVar, static user => new[] { user }.AsQueryable())
            .New<UserId>(out var idVar)
            .Sut(out var sutVar, idVar);

        var then = When
            .Invoked(sutVar, queryVar, static (sut, query) => SpecificationEvaluator.Default.GetQuery(query, sut));

        then
            .Result(static actual => actual.Should().BeEmpty());
    }

    [Fact]
    public async Task ExecuteAsync_Should_SatisfyWithCorrectId()
    {
        await Given
            .Database(out var databaseVar)
            .New<UserModel>(out var userVar)
            .New(out var idVar, userVar, static user => user.Id)
            .Sut(out var sutVar, idVar)
            .SaveAsync(userVar);

        var then = await When
            .InvokedAsync(sutVar, databaseVar, static async (sut, database, t) => (await sut.ExecuteAsync(database, t))!);

        then
            .Result(userVar, static (actual, user) => actual.Should().BeSameAs(user));
    }

    [Fact]
    public async Task ExecuteAsync_Should_NotSatisfyWithWrongId()
    {
        await Given
            .Database(out var databaseVar)
            .New<UserModel>(out var userVar)
            .New<UserId>(out var idVar)
            .Sut(out var sutVar, idVar)
            .SaveAsync(userVar);

        var then = await When
            .InvokedAsync(sutVar, databaseVar, static async (sut, database, t) => (await sut.ExecuteAsync(database, t))!);

        then
            .Result(static actual => actual.Should().BeNull());
    }
}

public sealed class ByIdFilterSpecificationTestsGivenContext : BaseDatabaseContextTestGivenContext<ByIdFilterSpecificationTestsGivenContext>
{
    public ByIdFilterSpecificationTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<UserId>();

    internal ByIdFilterSpecificationTestsGivenContext Sut(out IVariable<ByIdFilterSpecification<UserModel, UserId>> sut, IVariable<UserId> id) =>
        New(out sut, id, static value => new(value));
}
