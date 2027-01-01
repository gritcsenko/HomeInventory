using System.Diagnostics.CodeAnalysis;
using HomeInventory.Tests.Framework.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddDisposable and AddAsyncDisposable")]
public abstract class BaseIntegrationTest : BaseTest
{
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _testOutputHelper;

    protected BaseIntegrationTest(ITestOutputHelper testOutputHelper)
    {
        _client = _appFactory.CreateClient();
        _testOutputHelper = testOutputHelper;

        AddDisposable(_client);
        AddAsyncDisposable(_appFactory);
    }

    protected IEnumerable<RouteEndpoint> GetEndpoints() =>
        _appFactory
            .Services
            .GetServices<EndpointDataSource>()
            .SelectMany(static s => s.Endpoints)
            .OfType<RouteEndpoint>();

    protected ApiRequest Request(params IEnumerable<string> segments) =>
        _client.Request(segments).WithOutput(_testOutputHelper);
}
