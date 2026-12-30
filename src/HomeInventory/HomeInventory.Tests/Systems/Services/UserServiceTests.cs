using HomeInventory.Application.UserManagement;
using HomeInventory.Application.UserManagement.Interfaces;
using HomeInventory.Application.UserManagement.Interfaces.Commands;
using HomeInventory.Application.UserManagement.Interfaces.Queries;
using HomeInventory.Domain.Errors;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Errors;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;
using Microsoft.Extensions.Logging;

namespace HomeInventory.Tests.Systems.Services;

[UnitTest]
public class UserServiceTests : BaseTest
{
    private readonly IAuthenticationTokenGenerator _tokenGenerator = Substitute.For<IAuthenticationTokenGenerator>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ScopeAccessor _scopeAccessor = new(new ScopeContainer(new ScopeFactory()));
    private readonly FakeUserRepository _userRepository = new();
    private readonly ILogger<UserService> _logger = Substitute.For<ILogger<UserService>>();
    private readonly User _user;

    public UserServiceTests()
    {
        AutoFaker.CustomizeId<UserId>();
        AutoFaker.CustomizeEmail();
        AutoFaker.CustomizeUlid();
        _user = AutoFaker.Generate<User>();

        AddDisposable(_scopeAccessor.GetScope<IUserRepository>().Set(_userRepository));
        AddDisposable(_scopeAccessor.GetScope<IUnitOfWork>().Set(_userRepository));
    }

    private UserService CreateSut() => new(_tokenGenerator, _hasher, _scopeAccessor, DateTime, IdSuppliers.Ulid, _logger);

    #region AuthenticateAsync Tests

    [Fact]
    public async Task AuthenticateAsync_OnSuccess_ReturnsResult()
    {
        // Given
        var query = new AuthenticateQuery(_user.Email, _user.PasswordHash);
        var token = AutoFaker.Generate<string>();

        await SaveUserAsync(_user);
        _tokenGenerator.GenerateTokenAsync(_user, Cancellation.Token).Returns(token);
        _hasher.VarifyHashAsync(query.Password, _user.PasswordHash, Cancellation.Token).Returns(true);

        var sut = CreateSut();

        // When
        var result = await sut.AuthenticateAsync(query, Cancellation.Token);

        // Then
        using var scope = new AssertionScope();
        var subject = result.Should().BeSuccess().Subject;
        subject.Id.Should().Be(_user.Id);
        subject.Token.Should().Be(token);
    }

    [Fact]
    public async Task AuthenticateAsync_OnNotFound_ReturnsError()
    {
        // Given
        var query = AutoFaker.Generate<AuthenticateQuery>();

        var sut = CreateSut();

        // When
        var result = await sut.AuthenticateAsync(query, Cancellation.Token);

        // Then
        using var scope = new AssertionScope();
        result.Should().BeFail()
            .Which.Should().BeOfType<InvalidCredentialsError>();
#pragma warning disable CA2012 // Use ValueTasks correctly
        _ = _tokenGenerator.DidNotReceiveWithAnyArgs().GenerateTokenAsync(Arg.Any<User>(), Cancellation.Token);
#pragma warning restore CA2012 // Use ValueTasks correctly
    }

    [Fact]
    public async Task AuthenticateAsync_OnBadPassword_ReturnsError()
    {
        // Given
        var query = new AuthenticateQuery(_user.Email, AutoFaker.Generate<string>());
        await SaveUserAsync(_user);

        var sut = CreateSut();

        // When
        var result = await sut.AuthenticateAsync(query, Cancellation.Token);

        // Then
        using var scope = new AssertionScope();
        result.Should().BeFail()
            .Which.Should().BeOfType<InvalidCredentialsError>();
#pragma warning disable CA2012 // Use ValueTasks correctly
        _ = _tokenGenerator.DidNotReceiveWithAnyArgs().GenerateTokenAsync(Arg.Any<User>(), Cancellation.Token);
#pragma warning restore CA2012 // Use ValueTasks correctly
    }

    #endregion

    #region GetUserIdAsync Tests

    [Fact]
    public async Task GetUserIdAsync_OnSuccess_ReturnsResult()
    {
        // Given
        var query = new UserIdQuery(_user.Email);

        await SaveUserAsync(_user);

        var sut = CreateSut();

        // When
        var result = await sut.GetUserIdAsync(query, Cancellation.Token);

        // Then
        using var scope = new AssertionScope();
        result.Should().BeSuccess(x => x.UserId.Should().Be(_user.Id));
    }

    [Fact]
    public async Task GetUserIdAsync_OnNotFound_ReturnsError()
    {
        // Given
        var query = AutoFaker.Generate<UserIdQuery>();

        var sut = CreateSut();

        // When
        var result = await sut.GetUserIdAsync(query, Cancellation.Token);

        // Then
        using var scope = new AssertionScope();
        result.Should().BeFail()
           .Which.Should().BeOfType<NotFoundError>()
           .Which.Message.Should().Contain(query.Email.ToString());
    }

    #endregion

    #region RegisterAsync Tests

    [Fact]
    public async Task RegisterAsync_OnSuccess_ReturnsNone()
    {
        // Given
        var command = CreateRegisterCommand();

        var sut = CreateSut();

        // When
        var result = await sut.RegisterAsync(command, Cancellation.Token);

        // Then
        result.Should().BeSuccess();
    }

    [Fact]
    public async Task RegisterAsync_OnSuccess_StoresUser()
    {
        // Given
        var command = CreateRegisterCommand();
        var passwordHash = AutoFaker.Generate<string>();
        _hasher.HashAsync(command.Password, Cancellation.Token).Returns(passwordHash);

        var sut = CreateSut();

        // When
        _ = await sut.RegisterAsync(command, Cancellation.Token);

        // Then
        using var scope = new AssertionScope();
        var users = await GetSavedUsersAsync();
        var user = users.Should().ContainSingle().Subject;
        user.Email.Should().Be(command.Email);
        user.PasswordHash.Should().Be(passwordHash);
    }

    [Fact]
    public async Task RegisterAsync_OnDuplicateEmail_ReturnsError()
    {
        // Given
        await SaveUserAsync(_user);
        var command = new RegisterCommand(_user.Email, AutoFaker.Generate<string>());

        var sut = CreateSut();

        // When
        var result = await sut.RegisterAsync(command, Cancellation.Token);

        // Then
        result.Should().BeFailure().Which.Should().BeOfType<DuplicateEmailError>();
    }

    [Fact]
    public async Task RegisterAsync_OnDuplicateEmail_ChangesNothing()
    {
        // Given
        await SaveUserAsync(_user);
        var command = new RegisterCommand(_user.Email, AutoFaker.Generate<string>());

        var sut = CreateSut();

        // When
        _ = await sut.RegisterAsync(command, Cancellation.Token);

        // Then
        using var scope = new AssertionScope();
        var unsavedChanges = await _userRepository.SaveChangesAsync(Cancellation.Token);
        unsavedChanges.Should().Be(0);
        var users = await GetSavedUsersAsync();
        users.Should().ContainSingle().Which.Should().BeSameAs(_user);
    }

    #endregion

    private RegisterCommand CreateRegisterCommand()
    {
        AutoFaker.CustomizeFromFactory<RegisterCommand, Email, IIdSupplier<Ulid>>(static (e, s) => new(e, s.Supply().ToString()));
        return AutoFaker.Generate<RegisterCommand>();
    }

    private async Task SaveUserAsync(User user)
    {
        await _userRepository.AddAsync(user, Cancellation.Token);
        await _userRepository.SaveChangesAsync(Cancellation.Token);
    }

    private async Task<IEnumerable<User>> GetSavedUsersAsync() =>
        await _userRepository.GetAllAsync(Cancellation.Token).ToArrayAsync(Cancellation.Token);
}
