using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using HomeInventory.Contracts;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Web.Authorization.Dynamic;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class AccessTokenTests : BaseTest
{
    private static readonly Uri _registerRoute = new("/api/users/manage/register", UriKind.Relative);
    private static readonly Uri _loginRoute = new("/api/authentication/login", UriKind.Relative);
    private static readonly Uri _permissionsRoute = new("/api/permissions", UriKind.Relative);
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public AccessTokenTests()
    {
        AutoFaker.CustomizeRegisterRequest();
        AddAsyncDisposable(_appFactory);
    }

    [Fact]
    public async Task Api_AcceptsToken_OfLoggedInUser()
    {
        using var sut = _appFactory.CreateClient();
        sut.DefaultRequestHeaders.Authorization = await LogInAsync(sut);

        using var response = await sut.GetAsync(_permissionsRoute, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Api_ReturnsReadPermission_ToLoggedInUser()
    {
        using var sut = _appFactory.CreateClient();
        sut.DefaultRequestHeaders.Authorization = await LogInAsync(sut);

        var permissions = await sut.GetFromJsonAsync<IEnumerable<string>>(_permissionsRoute, Cancellation.Token);

        permissions.Should().Contain(nameof(PermissionType.ReadPermission));
    }

    [Fact]
    public async Task Api_RejectsRequest_WithoutToken()
    {
        using var sut = _appFactory.CreateClient();

        using var response = await sut.GetAsync(_permissionsRoute, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Api_RejectsToken_SignedByAnotherKey()
    {
        await using var anotherFactory = new ApiFactory<Api.AppBuilder>();
        using var anotherClient = anotherFactory.CreateClient();
        using var sut = _appFactory.CreateClient();
        sut.DefaultRequestHeaders.Authorization = await LogInAsync(anotherClient);

        using var response = await sut.GetAsync(_permissionsRoute, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<AuthenticationHeaderValue> LogInAsync(HttpClient client)
    {
        var user = AutoFaker.Generate<RegisterRequest>();
        using var registered = await client.PostAsJsonAsync(_registerRoute, user, Cancellation.Token);
        registered.EnsureSuccessStatusCode();
        using var loggedIn = await client.PostAsJsonAsync(_loginRoute, new LoginRequest(user.Email, user.Password), Cancellation.Token);
        loggedIn.EnsureSuccessStatusCode();
        var body = (await loggedIn.Content.ReadFromJsonAsync<LoginResponse>(Cancellation.Token))!;
        return new(JwtBearerDefaults.AuthenticationScheme, body.Token);
    }
}
