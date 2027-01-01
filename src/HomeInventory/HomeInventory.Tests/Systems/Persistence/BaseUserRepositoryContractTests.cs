using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;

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
        const int count = 3;
        await Given
            .New<User>(out var usersVar, count)
            .Sut(out var sutVar, out var unitOfWorkVar)
            .AddAsync(sutVar, usersVar);

        var then = await When
            .InvokedAsync(unitOfWorkVar[0], static (unitOfWork, t) => unitOfWork.SaveChangesAsync(t));

        then
            .Result(static actual => actual.Should().Be(count));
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

        var then = When
            .Caught(unitOfWorkVar, static (unitOfWork, t) => unitOfWork.SaveChangesAsync(t));

        await then
            .ExceptionAsync<ArgumentException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }
}
