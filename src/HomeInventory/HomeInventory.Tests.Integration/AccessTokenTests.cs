using System.Diagnostics.CodeAnalysis;
using System.Net;
using HomeInventory.Contracts;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Framework.Http;
using HomeInventory.Web.Authorization.Dynamic;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class AccessTokenTests : BaseTest
{
    private const string _registerRoute = "/api/users/manage/register";
    private const string _loginRoute = "/api/authentication/login";
    private const string _permissionsRoute = "/api/permissions";
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public AccessTokenTests()
    {
        Fixture.CustomizeRegisterRequest();
        AddAsyncDisposable(_appFactory);
    }

    [Fact]
    public async Task Api_AcceptsToken_OfLoggedInUser()
    {
        using var sut = _appFactory.CreateClient();
        var token = await LogInAsync(sut);

        using var response = await sut.Request(_permissionsRoute).WithOAuthBearerToken(token).GetAsync(Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Api_ReturnsReadPermission_ToLoggedInUser()
    {
        using var sut = _appFactory.CreateClient();
        var token = await LogInAsync(sut);

        var permissions = await sut.Request(_permissionsRoute).WithOAuthBearerToken(token).GetAsync(Cancellation.Token).ReceiveJson<IEnumerable<string>>(Cancellation.Token);

        permissions.Should().Contain(nameof(PermissionType.ReadPermission));
    }

    [Fact]
    public async Task Api_RejectsRequest_WithoutToken()
    {
        using var sut = _appFactory.CreateClient();

        using var response = await sut.Request(_permissionsRoute).AllowAnyHttpStatus().GetAsync(Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Api_RejectsToken_SignedByAnotherKey()
    {
        await using var anotherFactory = new ApiFactory<Api.AppBuilder>();
        using var anotherClient = anotherFactory.CreateClient();
        using var sut = _appFactory.CreateClient();
        var token = await LogInAsync(anotherClient);

        using var response = await sut.Request(_permissionsRoute).WithOAuthBearerToken(token).AllowAnyHttpStatus().GetAsync(Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<string> LogInAsync(HttpClient client)
    {
        var user = Fixture.Create<RegisterRequest>();
        using var registered = await client.Request(_registerRoute).PostJsonAsync(user, Cancellation.Token);
        var body = await client.Request(_loginRoute)
            .PostJsonAsync(new LoginRequest(user.Email, user.Password), Cancellation.Token)
            .ReceiveJson<LoginResponse>(Cancellation.Token);
        return body.Token;
    }
}
