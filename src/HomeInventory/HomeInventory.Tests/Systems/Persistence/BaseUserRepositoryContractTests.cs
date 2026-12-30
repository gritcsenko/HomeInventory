using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

public abstract class BaseUserRepositoryContractTests : BaseTest
{
    private readonly IUserRepository _sut;
    private readonly IUnitOfWork _unitOfWork;

    protected BaseUserRepositoryContractTests(Func<BaseUserRepositoryContractTests, (IUserRepository Repository, IUnitOfWork UnitOfWork)> createSut)
    {
        AutoFaker.CustomizeId<UserId>();
        AutoFaker.CustomizeEmail();
        (_sut, _unitOfWork) = createSut(this);
    }

    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnTrue_WhenUserSaved()
    {
        var user = await SaveNewUserAsync();

        var actual = await _sut.IsUserHasEmailAsync(user.Email, Cancellation.Token);

        actual.Should().BeTrue();
    }

    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnFalse_WhenOnlyOtherUserSaved()
    {
        await SaveNewUserAsync();
        var email = AutoFaker.Generate<Email>();

        var actual = await _sut.IsUserHasEmailAsync(email, Cancellation.Token);

        actual.Should().BeFalse();
    }

    [Fact]
    public async Task IsUserHasEmailAsync_ShouldReturnFalse_WhenAddedUserNotSaved()
    {
        var user = AutoFaker.Generate<User>();
        await _sut.AddAsync(user, Cancellation.Token);

        var actual = await _sut.IsUserHasEmailAsync(user.Email, Cancellation.Token);

        actual.Should().BeFalse();
    }

    [Fact]
    public async Task FindFirstByEmailUserOptionalAsync_ShouldReturnUser_WhenUserSaved()
    {
        var user = await SaveNewUserAsync();

        var actual = await _sut.FindFirstByEmailUserOptionalAsync(user.Email, Cancellation.Token);

        actual.Should().BeSome().Which.Should().BeEquivalentTo(user);
    }

    [Fact]
    public async Task FindFirstByEmailUserOptionalAsync_ShouldReturnNone_WhenOnlyOtherUserSaved()
    {
        await SaveNewUserAsync();
        var email = AutoFaker.Generate<Email>();

        var actual = await _sut.FindFirstByEmailUserOptionalAsync(email, Cancellation.Token);

        actual.Should().BeNone();
    }

    [Fact]
    public async Task HasPermissionAsync_ShouldReturnTrue_WhenUserSaved()
    {
        var user = await SaveNewUserAsync();
        var permission = AutoFaker.Generate<string>();

        var actual = await _sut.HasPermissionAsync(user.Id, permission, Cancellation.Token);

        actual.Should().BeTrue();
    }

    [Fact]
    public async Task HasPermissionAsync_ShouldReturnFalse_WhenOnlyOtherUserSaved()
    {
        await SaveNewUserAsync();
        var userId = AutoFaker.Generate<UserId>();
        var permission = AutoFaker.Generate<string>();

        var actual = await _sut.HasPermissionAsync(userId, permission, Cancellation.Token);

        actual.Should().BeFalse();
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnFalse_WhenNothingSaved()
    {
        var actual = await _sut.AnyAsync(Cancellation.Token);

        actual.Should().BeFalse();
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnTrue_WhenUserSaved()
    {
        await SaveNewUserAsync();

        var actual = await _sut.AnyAsync(Cancellation.Token);

        actual.Should().BeTrue();
    }

    [Fact]
    public async Task CountAsync_ShouldReturnNumberOfSavedUsers()
    {
        var users = await SaveNewUsersAsync();

        var actual = await _sut.CountAsync(Cancellation.Token);

        actual.Should().Be(users.Count);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnSavedUsers()
    {
        var users = await SaveNewUsersAsync();

        var actual = await _sut.GetAllAsync(Cancellation.Token).ToArrayAsync(Cancellation.Token);

        actual.Should().BeEquivalentTo(users);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReplaceSavedUser()
    {
        var updated = CreateUpdated(await SaveNewUserAsync());

        await _sut.UpdateAsync(updated, Cancellation.Token);

        await _unitOfWork.SaveChangesAsync(Cancellation.Token);
        var actual = await GetSavedUsersAsync();
        actual.Should().ContainSingle().Which.Should().BeEquivalentTo(updated);
    }

    [Fact]
    public async Task UpdateRangeAsync_ShouldReplaceSavedUsers()
    {
        var users = await SaveNewUsersAsync();
        var updated = users.Select(CreateUpdated).ToArray();

        await _sut.UpdateRangeAsync(updated, Cancellation.Token);

        await _unitOfWork.SaveChangesAsync(Cancellation.Token);
        var actual = await GetSavedUsersAsync();
        actual.Should().BeEquivalentTo(updated);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveOnlyGivenUser()
    {
        var deleted = await SaveNewUserAsync();
        var remaining = await SaveNewUserAsync();

        await _sut.DeleteAsync(deleted, Cancellation.Token);

        await _unitOfWork.SaveChangesAsync(Cancellation.Token);
        var actual = await GetSavedUsersAsync();
        actual.Should().ContainSingle().Which.Should().BeEquivalentTo(remaining);
    }

    [Fact]
    public async Task DeleteRangeAsync_ShouldRemoveSavedUsers()
    {
        var users = await SaveNewUsersAsync();

        await _sut.DeleteRangeAsync(users, Cancellation.Token);

        await _unitOfWork.SaveChangesAsync(Cancellation.Token);
        var actual = await GetSavedUsersAsync();
        actual.Should().BeEmpty();
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnZero_WhenNothingChanged()
    {
        var actual = await _unitOfWork.SaveChangesAsync(Cancellation.Token);

        actual.Should().Be(0);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnNumberOfChanges_WhenUsersAdded()
    {
        var users = AutoFaker.Generate<User>(3).ToArray();
        await _sut.AddRangeAsync(users, Cancellation.Token);

        var actual = await _unitOfWork.SaveChangesAsync(Cancellation.Token);

        actual.Should().Be(users.Length);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnZero_WhenChangesAlreadySaved()
    {
        await SaveNewUserAsync();

        var actual = await _unitOfWork.SaveChangesAsync(Cancellation.Token);

        actual.Should().Be(0);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenAddedUserAlreadySaved()
    {
        var user = await SaveNewUserAsync();
        await _sut.AddAsync(user, Cancellation.Token);

        var act = () => _unitOfWork.SaveChangesAsync(Cancellation.Token);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenUpdatedUserNeverSaved()
    {
        await _sut.UpdateAsync(AutoFaker.Generate<User>(), Cancellation.Token);

        var act = () => _unitOfWork.SaveChangesAsync(Cancellation.Token);

        await act.Should().ThrowAsync<DbUpdateConcurrencyException>();
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrow_WhenDeletedUserNeverSaved()
    {
        await _sut.DeleteAsync(AutoFaker.Generate<User>(), Cancellation.Token);

        var act = () => _unitOfWork.SaveChangesAsync(Cancellation.Token);

        await act.Should().ThrowAsync<DbUpdateConcurrencyException>();
    }

    private async Task<User> SaveNewUserAsync()
    {
        var user = AutoFaker.Generate<User>();
        await _sut.AddAsync(user, Cancellation.Token);
        await _unitOfWork.SaveChangesAsync(Cancellation.Token);
        return user;
    }

    private async Task<IReadOnlyCollection<User>> SaveNewUsersAsync()
    {
        var users = AutoFaker.Generate<User>(3).ToArray();
        await _sut.AddRangeAsync(users, Cancellation.Token);
        await _unitOfWork.SaveChangesAsync(Cancellation.Token);
        return users;
    }

    private async Task<IReadOnlyCollection<User>> GetSavedUsersAsync() =>
        await _sut.GetAllAsync(Cancellation.Token).ToArrayAsync(Cancellation.Token);

    private User CreateUpdated(User user) =>
        new(user.Id)
        {
            Email = AutoFaker.Generate<Email>(),
            PasswordHash = AutoFaker.Generate<string>(),
        };
}
