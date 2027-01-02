using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.UserManagement;
using HomeInventory.Infrastructure.UserManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class UserRepositoryTests() : BaseTest<UserRepositoryTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task AddAsync_Should_CreateUser_AccordingToSpec()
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
            .Result(static actual => actual.Should().Be(1));
    }

    [Fact]
    public async Task AddAsync_Should_SaveLastValues_WhenUserIsAddedTwice()
    {
        Given
            .Database(out var databaseVar)
            .New<User>(out var userVar)
            .New<Email>(out var emailVar)
            .WithEmail(out var changedVar, userVar, emailVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, changedVar, databaseVar, static async (sut, user, changed, database, t) =>
            {
                await sut.AddAsync(user, t);
                await sut.AddAsync(changed, t);
                await database.SaveChangesAsync(t);
                return await database.GetDbSet<UserModel>().ToArrayAsync(t);
            });

        then
            .Result(changedVar, static (actual, changed) => actual.Should().ContainSingle().Which.Email.Should().Be(changed.Email.Value));
    }

    [Fact]
    public async Task AddAsync_Should_SaveEvents()
    {
        Given
            .New<User>(out var userVar)
            .EventsPersistence(out var eventsPersistenceVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.AddAsync(user, t));

        then
            .EnsureThat(eventsPersistenceVar, userVar, static (eventsPersistence, user) => eventsPersistence.ReceivedCalls().Should().ContainSingle().Which.GetArguments().Should().HaveElementAt(0, user));
    }

    [Fact]
    public async Task IsUserHasEmailAsync_Should_ReturnTrue_WhenUserAdded()
    {
        await Given
            .New<User>(out var userVar)
            .Model(out var modelVar, userVar)
            .Sut(out var sutVar)
            .SaveAsync(modelVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.IsUserHasEmailAsync(user.Email, t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task FindFirstByEmailUserOptionalAsync_Should_ReturnCorrectUser_WhenUserAdded()
    {
        await Given
            .New<User>(out var userVar)
            .Model(out var modelVar, userVar)
            .Sut(out var sutVar)
            .SaveAsync(modelVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.FindFirstByEmailUserOptionalAsync(user.Email, t));

        then
            .Result(userVar, static (actual, user) => actual.Should().Be(user));
    }

    [Fact]
    public async Task HasPermissionAsync_Should_ReturnTrue_WhenUserAdded()
    {
        await Given
            .New<User>(out var userVar)
            .Model(out var modelVar, userVar)
            .New<string>(out var permissionVar)
            .Sut(out var sutVar)
            .SaveAsync(modelVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, permissionVar, static (sut, user, permission, t) => sut.HasPermissionAsync(user.Id, permission, t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }
}

public sealed class UserRepositoryTestsGivenContext : BaseRepositoryTestGivenContext<UserRepositoryTestsGivenContext>
{
    private readonly IFixture _fixture;

    public UserRepositoryTestsGivenContext(BaseTest test)
        : base(test)
    {
        _fixture = test.Fixture;
        _fixture.CustomizeId<UserId>();
        _fixture.CustomizeEmail();
    }

    internal UserRepositoryTestsGivenContext Sut(out IVariable<UserRepository> sut) =>
        New(out sut, () => new(Context, SpecificationEvaluator.Default, PersistenceService, new(DateTime)));

    internal UserRepositoryTestsGivenContext EventsPersistence(out IVariable<IEventsPersistenceService> eventsPersistence) =>
        New(out eventsPersistence, () => PersistenceService);

    internal UserRepositoryTestsGivenContext WithEmail(out IVariable<User> changed, IVariable<User> user, IVariable<Email> email) =>
        New(out changed, user, email, static (u, e) => new User(u.Id) { Email = e, PasswordHash = u.PasswordHash });

    internal UserRepositoryTestsGivenContext Model(out IVariable<UserModel> model, IVariable<User> user) =>
        New(out model, user, CreateModel);

    private UserModel CreateModel(User user) =>
        _fixture.Build<UserModel>()
            .With(static x => x.Id, user.Id)
            .With(static x => x.Email, user.Email.Value)
            .With(static x => x.PasswordHash, user.PasswordHash)
            .Create();
}
