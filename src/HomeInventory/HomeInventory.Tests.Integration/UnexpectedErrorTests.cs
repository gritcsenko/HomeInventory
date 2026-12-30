using System.Diagnostics.CodeAnalysis;
using System.Net;
using HomeInventory.Application.UserManagement.Interfaces;
using HomeInventory.Contracts.UserManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class UnexpectedErrorTests : BaseTest
{
    private static readonly Uri _registerRoute = new("/api/users/manage/register", UriKind.Relative);
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public UnexpectedErrorTests()
    {
        AutoFaker.CustomizeRegisterRequest();
        AddAsyncDisposable(_appFactory);
    }

    [Fact]
    public async Task Api_HidesExceptionMessage_InProduction()
    {
        var message = AutoFaker.Generate<string>();
        await using var sut = CreateSut(Environments.Production, message);
        using var client = sut.CreateClient();

        using var response = await client.PostAsJsonAsync(_registerRoute, AutoFaker.Generate<RegisterRequest>(), Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        var body = await response.Content.ReadAsStringAsync(Cancellation.Token);
        body.Should().NotBeEmpty()
            .And.NotContain(message);
    }

    [Fact]
    public async Task Api_ReturnsExceptionMessage_InDevelopment()
    {
        var message = AutoFaker.Generate<string>();
        await using var sut = CreateSut(Environments.Development, message);
        using var client = sut.CreateClient();

        using var response = await client.PostAsJsonAsync(_registerRoute, AutoFaker.Generate<RegisterRequest>(), Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        var problem = (await response.Content.ReadFromJsonAsync<ProblemDetails>(Cancellation.Token))!;
        problem.Detail.Should().Be(message);
    }

    private WebApplicationFactory<Api.AppBuilder> CreateSut(string environment, string message) =>
        _appFactory.WithWebHostBuilder(builder => builder
            .UseEnvironment(environment)
            .ConfigureTestServices(services => services.AddScoped<IUserService>(_ => throw new InvalidOperationException(message))));
}
