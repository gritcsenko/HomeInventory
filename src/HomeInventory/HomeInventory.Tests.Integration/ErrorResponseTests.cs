using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Mime;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class ErrorResponseTests : BaseTest
{
    private static readonly Uri _registerRoute = new("/api/users/manage/register", UriKind.Relative);
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public ErrorResponseTests() => AddAsyncDisposable(_appFactory);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Api_ReturnsProblem_WhenJsonIsMalformed(bool throwOnBadRequest)
    {
        await using var sut = _appFactory.WithWebHostBuilder(builder => builder
            .ConfigureTestServices(services => services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = throwOnBadRequest)));
        using var client = sut.CreateClient();
        using var content = new StringContent("{", Encoding.UTF8, MediaTypeNames.Application.Json);

        using var response = await client.PostAsync(_registerRoute, content, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = (await response.Content.ReadFromJsonAsync<ProblemDetails>(Cancellation.Token))!;
        problem.Status.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Theory]
    [InlineData("""{"email":"a@example.test","email":"b@example.test","password":"Passw0rd!x1"}""")]
    [InlineData("""{"email":"a@example.test","password":"Passw0rd!x1","isAdmin":true}""")]
    public async Task Api_ReturnsProblem_WhenJsonHasUnexpectedProperty(string json)
    {
        using var sut = _appFactory.CreateClient();
        using var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);

        using var response = await sut.PostAsync(_registerRoute, content, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = (await response.Content.ReadFromJsonAsync<ProblemDetails>(Cancellation.Token))!;
        problem.Status.Should().Be(StatusCodes.Status400BadRequest);
    }
}
