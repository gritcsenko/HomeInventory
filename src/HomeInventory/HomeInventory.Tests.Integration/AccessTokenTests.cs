using System.Diagnostics.CodeAnalysis;
using System.Net;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Framework.Http;
using HomeInventory.Web.Authorization.Dynamic;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class AccessTokenTests : BaseTest
{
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
        var token = await sut.LogInAsync(Fixture.Create<RegisterRequest>(), Cancellation.Token);

        using var response = await sut.Request(ApiRoutes.Permissions).WithOAuthBearerToken(token).GetAsync(Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Api_ReturnsReadPermission_ToLoggedInUser()
    {
        using var sut = _appFactory.CreateClient();
        var token = await sut.LogInAsync(Fixture.Create<RegisterRequest>(), Cancellation.Token);

        var permissions = await sut.Request(ApiRoutes.Permissions).WithOAuthBearerToken(token).GetAsync(Cancellation.Token).ReceiveJson<IEnumerable<string>>(Cancellation.Token);

        permissions.Should().Contain(nameof(PermissionType.ReadPermission));
    }

    [Fact]
    public async Task Api_RejectsRequest_WithoutToken()
    {
        using var sut = _appFactory.CreateClient();

        using var response = await sut.Request(ApiRoutes.Permissions).AllowAnyHttpStatus().GetAsync(Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Api_RejectsToken_SignedByAnotherKey()
    {
        await using var anotherFactory = new ApiFactory<Api.AppBuilder>();
        using var anotherClient = anotherFactory.CreateClient();
        using var sut = _appFactory.CreateClient();
        var token = await anotherClient.LogInAsync(Fixture.Create<RegisterRequest>(), Cancellation.Token);

        using var response = await sut.Request(ApiRoutes.Permissions).WithOAuthBearerToken(token).AllowAnyHttpStatus().GetAsync(Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
