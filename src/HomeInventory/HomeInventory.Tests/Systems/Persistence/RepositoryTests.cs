using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Framework.Specifications;
using HomeInventory.Infrastructure.UserManagement.Models;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class RepositoryTests() : BaseTest<RepositoryTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task AddAsync_ShouldAdd()
    {
        Given
            .Database(out var databaseVar)
            .New<User>(out var userVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, databaseVar, static async (sut, user, database, t) =>
            {
                await sut.AddAsync(user, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(databaseVar, static database => database.Set<UserModel>().Should().ContainSingle());
    }

    [Fact]
    public async Task AddRangeAsync_ShouldAdd()
    {
        Given
            .Database(out var databaseVar)
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, usersVar, databaseVar, static async (sut, users, database, t) =>
            {
                await sut.AddRangeAsync(users, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(databaseVar, usersVar, static (database, users) => database.Set<UserModel>().Should().HaveSameCount(users));
    }

    [Fact]
    public async Task UpdateAsync_ShouldChangeExisting()
    {
        await Given
            .Database(out var databaseVar)
            .New<User>(out var userVar)
            .Updated(out var updatedVar, userVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, updatedVar, databaseVar, static async (sut, updated, database, t) =>
            {
                await sut.UpdateAsync(updated, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(databaseVar, updatedVar, static (database, updated) => database.Set<UserModel>().Should().ContainSingle().Which.PasswordHash.Should().Be(updated.PasswordHash));
    }

    [Fact]
    public async Task UpdateRangeAsync_ShouldChangeExisting()
    {
        await Given
            .Database(out var databaseVar)
            .New<User[]>(out var usersVar)
            .Updated(out var updatedVar, usersVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, usersVar);

        var then = await When
            .InvokedAsync(sutVar, updatedVar, databaseVar, static async (sut, updated, database, t) =>
            {
                await sut.UpdateRangeAsync(updated, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(databaseVar, updatedVar, static (database, updated) =>
                database.Set<UserModel>().Select(static x => x.PasswordHash).Should().BeEquivalentTo(updated.Select(static x => x.PasswordHash)));
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveExisting()
    {
        await Given
            .Database(out var databaseVar)
            .New<User>(out var userVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, databaseVar, static async (sut, user, database, t) =>
            {
                await sut.DeleteAsync(user, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(databaseVar, static database => database.Set<UserModel>().Should().BeEmpty());
    }

    [Fact]
    public async Task DeleteRangeAsync_ShouldRemoveExisting()
    {
        await Given
            .Database(out var databaseVar)
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, usersVar);

        var then = await When
            .InvokedAsync(sutVar, usersVar, databaseVar, static async (sut, users, database, t) =>
            {
                await sut.DeleteRangeAsync(users, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(databaseVar, static database => database.Set<UserModel>().Should().BeEmpty());
    }

    [Fact]
    public async Task FindFirstOptionalAsync_ShouldFindExisting()
    {
        await Given
            .New<User>(out var userVar)
            .New(out var idVar, userVar, static user => user.Id)
            .Filter(out var filterVar, idVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, filterVar, static (sut, filter, t) => sut.FindFirstOptionAsync(filter, t));

        then
            .Result(static actual => actual.Should().BeSome());
    }

    [Fact]
    public async Task FindFirstOptionalAsync_ShouldNotFindNonExisting()
    {
        Given
            .New<UserId>(out var idVar)
            .Filter(out var filterVar, idVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, filterVar, static (sut, filter, t) => sut.FindFirstOptionAsync(filter, t));

        then
            .Result(static actual => actual.Should().BeNone());
    }

    [Fact]
    public async Task HasAsync_ShouldFindExisting()
    {
        await Given
            .New<User>(out var userVar)
            .New(out var idVar, userVar, static user => user.Id)
            .Filter(out var filterVar, idVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, filterVar, static (sut, filter, t) => sut.HasAsync(filter, t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnExpected()
    {
        await Given
            .New<UserModel>(out var modelVar)
            .Sut(out var sutVar)
            .SaveAsync(modelVar);

        var then = await When
            .InvokedAsync(sutVar[0], static async (sut, t) => await sut.GetAllAsync(t).ToArrayAsync(t));

        then
            .Result(static actual => actual.Should().ContainSingle());
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnFalse_WhenNoModels()
    {
        Given
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.AnyAsync(t));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnTrue_WhenModelsStored()
    {
        await Given
            .New<UserModel>(out var modelVar)
            .Sut(out var sutVar)
            .SaveAsync(modelVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.AnyAsync(t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task CountAsync_ShouldReturnCorrectCount(int expectedCount)
    {
        await Given
            .New(out var countVar, () => expectedCount)
            .New<UserModel>(out var modelsVar, expectedCount)
            .Sut(out var sutVar)
            .SaveAsync(modelsVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.CountAsync(t));

        then
            .Result(countVar, static (actual, expected) => actual.Should().Be(expected));
    }
}

public sealed class RepositoryTestsGivenContext : BaseRepositoryTestGivenContext<RepositoryTestsGivenContext>
{
    public RepositoryTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<UserId>();

    internal RepositoryTestsGivenContext Sut(out IVariable<FakeRepository> sut) =>
        New(out sut, () => new(Context, PersistenceService, TimeProvider));

    internal RepositoryTestsGivenContext Filter(out IVariable<ByIdFilterSpecification<UserModel, UserId>> filter, IVariable<UserId> id) =>
        New(out filter, id, static value => new(value));

    internal RepositoryTestsGivenContext Updated(out IVariable<User> updated, IVariable<User> user) =>
        New(out updated, user, CreateUpdated);

    internal RepositoryTestsGivenContext Updated(out IVariable<User[]> updated, IVariable<User[]> users) =>
        New(out updated, users, values => [.. values.Select(CreateUpdated)]);

    internal async Task SaveAsync(IVariable<FakeRepository> repository, IVariable<User> user)
    {
        await GetValue(repository).AddAsync(GetValue(user), Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);
    }

    internal async Task SaveAsync(IVariable<FakeRepository> repository, IVariable<User[]> users)
    {
        await GetValue(repository).AddRangeAsync(GetValue(users), Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);
    }

    private User CreateUpdated(User user) =>
        new(user.Id)
        {
            Email = user.Email,
            PasswordHash = Create<string>(),
        };
}

internal sealed class FakeRepository(IDatabaseContext context, IEventsPersistenceService persistenceService, TimeProvider timeProvider) : Repository<UserModel, User, UserId>(context, SpecificationEvaluator.Default, persistenceService, new UserMapper(timeProvider))
{
}
