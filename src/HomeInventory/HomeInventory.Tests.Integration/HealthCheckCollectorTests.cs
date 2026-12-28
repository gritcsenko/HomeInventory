using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class HealthCheckCollectorTests : BaseTest
{
    private static readonly TimeSpan _collectionTimeout = TimeSpan.FromSeconds(30);
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public HealthCheckCollectorTests() => AddAsyncDisposable(_appFactory);

    [Fact]
    public async Task Collector_CollectsReport_WhenApiStarts()
    {
        _appFactory.StartServer();

        var report = await _appFactory.Services.GetRequiredService<ReportInterceptor>().Collected.WaitAsync(_collectionTimeout, Cancellation.Token);

        report.Should().NotBeNull();
    }
}
