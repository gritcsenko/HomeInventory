using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using HomeInventory.Tests.Framework.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class ErrorResponseTests : BaseTest
{
    private const string _registerRoute = "/api/users/manage/register";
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

        using var response = await client.Request(_registerRoute).AllowAnyHttpStatus().PostAsync(content, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.GetJsonAsync<ProblemDetails>(Cancellation.Token);
        problem.Status.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Theory]
    [InlineData("""{"email":"a@example.test","email":"b@example.test","password":"Passw0rd!x1"}""")]
    [InlineData("""{"email":"a@example.test","password":"Passw0rd!x1","isAdmin":true}""")]
    public async Task Api_ReturnsProblem_WhenJsonHasUnexpectedProperty(string json)
    {
        using var sut = _appFactory.CreateClient();
        using var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);

        using var response = await sut.Request(_registerRoute).AllowAnyHttpStatus().PostAsync(content, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.GetJsonAsync<ProblemDetails>(Cancellation.Token);
        problem.Status.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Theory]
    [InlineData("""{"password":"Passw0rd!x1"}""", "'email' is missing.")]
    [InlineData("""{"email":"a@example.test","password":null}""", "'password' is not valid.")]
    [InlineData("""{}""", "'email' is missing.", "'password' is missing.")]
    public async Task Api_NamesInvalidProperties_InProduction(string json, params string[] expected)
    {
        await using var sut = _appFactory.WithWebHostBuilder(static builder => builder.UseEnvironment(Environments.Production));
        using var client = sut.CreateClient();
        using var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);

        using var response = await client.Request(_registerRoute).AllowAnyHttpStatus().PostAsync(content, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.GetJsonAsync<JsonElement>(Cancellation.Token);
        problem.GetProperty("errors").EnumerateArray().Select(static error => error.GetProperty("message").GetString()).Should().BeEquivalentTo(expected);
    }
}
