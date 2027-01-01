using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

public abstract class BaseUserRepositoryContractTests<TGiven>(Func<BaseTest<TGiven>, TGiven> createGiven) : BaseTest<TGiven>(createGiven)
    where TGiven : BaseUserRepositoryContractTestsGivenContext<TGiven>
{
    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnTrue_WhenUserSaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.IsUserHasEmailAsync(user.Email, t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnFalse_WhenOnlyOtherUserSaved()
    {
        Given
            .New<User>(out var userVar)
            .New<Email>(out var emailVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, emailVar, static (sut, email, t) => sut.IsUserHasEmailAsync(email, t));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnFalse_WhenAddedUserNotSaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out _);
        await Given.QueueAddAsync(sutVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.IsUserHasEmailAsync(user.Email, t));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public async Task FindFirstByEmailUserOptionalAsync_ShouldReturnUser_WhenUserSaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.FindFirstByEmailUserOptionalAsync(user.Email, t));

        then
            .Result(userVar, static (actual, user) => actual.Should().BeSome().Which.Should().BeEquivalentTo(user));
    }

    [Fact]
    public async Task FindFirstByEmailUserOptionalAsync_ShouldReturnNone_WhenOnlyOtherUserSaved()
    {
        Given
            .New<User>(out var userVar)
            .New<Email>(out var emailVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, emailVar, static (sut, email, t) => sut.FindFirstByEmailUserOptionalAsync(email, t));

        then
            .Result(static actual => actual.Should().BeNone());
    }

    [Fact]
    public async Task HasPermissionAsync_ShouldReturnTrue_WhenUserSaved()
    {
        Given
            .New<User>(out var userVar)
            .New<string>(out var permissionVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, userVar, permissionVar, static (sut, user, permission, t) => sut.HasPermissionAsync(user.Id, permission, t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task HasPermissionAsync_ShouldReturnFalse_WhenOnlyOtherUserSaved()
    {
        Given
            .New<User>(out var userVar)
            .New<UserId>(out var userIdVar)
            .New<string>(out var permissionVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, userIdVar, permissionVar, static (sut, userId, permission, t) => sut.HasPermissionAsync(userId, permission, t));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnFalse_WhenNothingSaved()
    {
        Given
            .Sut(out var sutVar, out _);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.AnyAsync(t));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnTrue_WhenUserSaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.AnyAsync(t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task CountAsync_ShouldReturnNumberOfSavedUsers()
    {
        Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, usersVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.CountAsync(t));

        then
            .Result(usersVar, static (actual, users) => actual.Should().Be(users.Length));
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnSavedUsers()
    {
        Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, usersVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar[0], static async (sut, t) => await sut.GetAllAsync(t).ToArrayAsync(t));

        then
            .Result(usersVar, static (actual, users) => actual.Should().BeEquivalentTo(users));
    }

    [Fact]
    public async Task UpdateAsync_ShouldReplaceSavedUser()
    {
        Given
            .New<User>(out var userVar)
            .Updated(out var updatedVar, userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, updatedVar, unitOfWorkVar, static async (sut, updated, unitOfWork, t) =>
            {
                await sut.UpdateAsync(updated, t);
                return await unitOfWork.SaveChangesAsync(t);
            });

        then
            .Ensure(sutVar, updatedVar, static (sut, updated) => sut.GetAllAsync().ToBlockingEnumerable().Should().ContainSingle().Which.Should().BeEquivalentTo(updated));
    }

    [Fact]
    public async Task UpdateRangeAsync_ShouldReplaceSavedUsers()
    {
        Given
            .New<User[]>(out var usersVar)
            .Updated(out var updatedVar, usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, usersVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, updatedVar, unitOfWorkVar, static async (sut, updated, unitOfWork, t) =>
            {
                await sut.UpdateRangeAsync(updated, t);
                return await unitOfWork.SaveChangesAsync(t);
            });

        then
            .Ensure(sutVar, updatedVar, static (sut, updated) => sut.GetAllAsync().ToBlockingEnumerable().Should().BeEquivalentTo(updated));
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveOnlyGivenUser()
    {
        Given
            .New<User>(out var deletedVar)
            .New<User>(out var remainingVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, deletedVar, Cancellation.Token);
        await Given.SaveAsync(sutVar, unitOfWorkVar, remainingVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, deletedVar, unitOfWorkVar, static async (sut, deleted, unitOfWork, t) =>
            {
                await sut.DeleteAsync(deleted, t);
                return await unitOfWork.SaveChangesAsync(t);
            });

        then
            .Ensure(sutVar, remainingVar, static (sut, remaining) => sut.GetAllAsync().ToBlockingEnumerable().Should().ContainSingle().Which.Should().BeEquivalentTo(remaining));
    }

    [Fact]
    public async Task DeleteRangeAsync_ShouldRemoveSavedUsers()
    {
        Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, usersVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(sutVar, usersVar, unitOfWorkVar, static async (sut, users, unitOfWork, t) =>
            {
                await sut.DeleteRangeAsync(users, t);
                return await unitOfWork.SaveChangesAsync(t);
            });

        then
            .Ensure(sutVar, static sut => sut.GetAllAsync().ToBlockingEnumerable().Should().BeEmpty());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnZero_WhenNothingChanged()
    {
        Given
            .Sut(out _, out var unitOfWorkVar);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static (unitOfWork, t) => unitOfWork.SaveChangesAsync(t));

        then
            .Result(static actual => actual.Should().Be(0));
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnNumberOfChanges_WhenUsersAdded()
    {
        Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.QueueAddAsync(sutVar, usersVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static (unitOfWork, t) => unitOfWork.SaveChangesAsync(t));

        then
            .Result(usersVar, static (actual, users) => actual.Should().Be(users.Length));
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnZero_WhenChangesAlreadySaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static (unitOfWork, t) => unitOfWork.SaveChangesAsync(t));

        then
            .Result(static actual => actual.Should().Be(0));
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenAddedUserAlreadySaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, userVar, Cancellation.Token);
        await Given.QueueAddAsync(sutVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static async (unitOfWork, t) => (await Record.ExceptionAsync(() => unitOfWork.SaveChangesAsync(t)))!);

        then
            .Result(static actual => actual.Should().BeAssignableTo<ArgumentException>());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenUpdatedUserNeverSaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.QueueUpdateAsync(sutVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static async (unitOfWork, t) => (await Record.ExceptionAsync(() => unitOfWork.SaveChangesAsync(t)))!);

        then
            .Result(static actual => actual.Should().BeAssignableTo<DbUpdateConcurrencyException>());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenDeletedUserNeverSaved()
    {
        Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar);
        await Given.QueueDeleteAsync(sutVar, userVar, Cancellation.Token);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static async (unitOfWork, t) => (await Record.ExceptionAsync(() => unitOfWork.SaveChangesAsync(t)))!);

        then
            .Result(static actual => actual.Should().BeAssignableTo<DbUpdateConcurrencyException>());
    }
}
