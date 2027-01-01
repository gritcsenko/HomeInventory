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
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.IsUserHasEmailAsync(user.Email, t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnFalse_WhenOnlyOtherUserSaved()
    {
        await Given
            .New<User>(out var userVar)
            .New<Email>(out var emailVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, emailVar, static (sut, email, t) => sut.IsUserHasEmailAsync(email, t));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnFalse_WhenAddedUserNotSaved()
    {
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out _)
            .AddAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.IsUserHasEmailAsync(user.Email, t));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public async Task FindFirstByEmailUserOptionalAsync_ShouldReturnUser_WhenUserSaved()
    {
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, static (sut, user, t) => sut.FindFirstByEmailUserOptionalAsync(user.Email, t));

        then
            .Result(userVar, static (actual, user) => actual.Should().BeSome().Which.Should().BeEquivalentTo(user));
    }

    [Fact]
    public async Task FindFirstByEmailUserOptionalAsync_ShouldReturnNone_WhenOnlyOtherUserSaved()
    {
        await Given
            .New<User>(out var userVar)
            .New<Email>(out var emailVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, emailVar, static (sut, email, t) => sut.FindFirstByEmailUserOptionalAsync(email, t));

        then
            .Result(static actual => actual.Should().BeNone());
    }

    [Fact]
    public async Task HasPermissionAsync_ShouldReturnTrue_WhenUserSaved()
    {
        await Given
            .New<User>(out var userVar)
            .New<string>(out var permissionVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

        var then = await When
            .InvokedAsync(sutVar, userVar, permissionVar, static (sut, user, permission, t) => sut.HasPermissionAsync(user.Id, permission, t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task HasPermissionAsync_ShouldReturnFalse_WhenOnlyOtherUserSaved()
    {
        await Given
            .New<User>(out var userVar)
            .New<UserId>(out var userIdVar)
            .New<string>(out var permissionVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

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
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.AnyAsync(t));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public async Task CountAsync_ShouldReturnNumberOfSavedUsers()
    {
        await Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, usersVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.CountAsync(t));

        then
            .Result(usersVar, static (actual, users) => actual.Should().Be(users.Length));
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnSavedUsers()
    {
        await Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, usersVar);

        var then = await When
            .InvokedAsync(sutVar[0], static async (sut, t) => await sut.GetAllAsync(t).ToArrayAsync(t));

        then
            .Result(usersVar, static (actual, users) => actual.Should().BeEquivalentTo(users));
    }

    [Fact]
    public async Task UpdateAsync_ShouldReplaceSavedUser()
    {
        await Given
            .New<User>(out var userVar)
            .Updated(out var updatedVar, userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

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
        await Given
            .New<User[]>(out var usersVar)
            .Updated(out var updatedVar, usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, usersVar);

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
        await Given
            .New<User>(out var deletedVar)
            .New<User>(out var remainingVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, deletedVar);
        await Given.SaveAsync(sutVar, unitOfWorkVar, remainingVar);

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
        await Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, usersVar);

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
        await Given
            .New<User[]>(out var usersVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .AddAsync(sutVar, usersVar);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static (unitOfWork, t) => unitOfWork.SaveChangesAsync(t));

        then
            .Result(usersVar, static (actual, users) => actual.Should().Be(users.Length));
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnZero_WhenChangesAlreadySaved()
    {
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static (unitOfWork, t) => unitOfWork.SaveChangesAsync(t));

        then
            .Result(static actual => actual.Should().Be(0));
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenAddedUserAlreadySaved()
    {
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .SaveAsync(sutVar, unitOfWorkVar, userVar);
        await Given.AddAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static async (unitOfWork, t) => (await Record.ExceptionAsync(() => unitOfWork.SaveChangesAsync(t)))!);

        then
            .Result(static actual => actual.Should().BeAssignableTo<ArgumentException>());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenUpdatedUserNeverSaved()
    {
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .UpdateAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static async (unitOfWork, t) => (await Record.ExceptionAsync(() => unitOfWork.SaveChangesAsync(t)))!);

        then
            .Result(static actual => actual.Should().BeAssignableTo<DbUpdateConcurrencyException>());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenDeletedUserNeverSaved()
    {
        await Given
            .New<User>(out var userVar)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .DeleteAsync(sutVar, userVar);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static async (unitOfWork, t) => (await Record.ExceptionAsync(() => unitOfWork.SaveChangesAsync(t)))!);

        then
            .Result(static actual => actual.Should().BeAssignableTo<DbUpdateConcurrencyException>());
    }
}
