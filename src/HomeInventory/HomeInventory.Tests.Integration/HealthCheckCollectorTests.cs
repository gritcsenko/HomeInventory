using System.Diagnostics.CodeAnalysis;
using HealthChecks.UI.Core;
using HealthChecks.UI.Core.HostedService;
using HealthChecks.UI.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "AddAsyncDisposable disposes the factory later.")]
[SuppressMessage("Maintainability", "CA1515:Consider making public types internal", Justification = "Test")]
public sealed class HealthCheckCollectorTests : BaseTest
{
    private static readonly TimeSpan _collectionTimeout = TimeSpan.FromSeconds(30);
    private readonly WebApplicationFactory<Api.AppBuilder> _appFactory = new();

    public HealthCheckCollectorTests() => AddAsyncDisposable(_appFactory);

    [Fact]
    public async Task Collector_CollectsReport_WhenApiStarts()
    {
        var interceptor = new ReportInterceptor();
        await using var sut = _appFactory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<IHealthCheckCollectorInterceptor>(interceptor)));

        sut.StartServer();

        var report = await interceptor.Collected.WaitAsync(_collectionTimeout, Cancellation.Token);
        report.Should().NotBeNull();
    }

    private sealed class ReportInterceptor : IHealthCheckCollectorInterceptor
    {
        private readonly TaskCompletionSource<UIHealthReport> _collected = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<UIHealthReport> Collected => _collected.Task;

        public ValueTask OnCollectExecuting(HealthCheckConfiguration healthCheck) => ValueTask.CompletedTask;

        public ValueTask OnCollectExecuted(UIHealthReport report)
        {
            _collected.TrySetResult(report);
            return ValueTask.CompletedTask;
        }
    }
}
