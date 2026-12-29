using System.Diagnostics.CodeAnalysis;
using System.Net;
using HomeInventory.Application.UserManagement.Interfaces;
using HomeInventory.Contracts.UserManagement;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class UnexpectedErrorTests : BaseTest
{
    private static readonly Uri _registerRoute = new("/api/users/manage/register", UriKind.Relative);
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public UnexpectedErrorTests()
    {
        Fixture.CustomizeRegisterRequest();
        AddAsyncDisposable(_appFactory);
    }

    [Fact]
    public async Task Api_HidesExceptionMessage_WhenServiceFails()
    {
        var message = Fixture.Create<string>();
        await using var sut = _appFactory.WithWebHostBuilder(builder => builder
            .ConfigureTestServices(services => services.AddScoped<IUserService>(_ => throw new InvalidOperationException(message))));
        using var client = sut.CreateClient();

        using var response = await client.PostAsJsonAsync(_registerRoute, Fixture.Create<RegisterRequest>(), Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        var body = await response.Content.ReadAsStringAsync(Cancellation.Token);
        body.Should().NotBeEmpty()
            .And.NotContain(message);
    }
}
