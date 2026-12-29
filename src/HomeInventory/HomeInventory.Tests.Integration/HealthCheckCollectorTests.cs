using System.Diagnostics.CodeAnalysis;
using HealthChecks.UI.Core;
using HealthChecks.UI.Core.HostedService;
using HealthChecks.UI.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class HealthCheckCollectorTests : BaseTest
{
    private static readonly TimeSpan _collectionTimeout = TimeSpan.FromSeconds(30);
    private readonly WebApplicationFactory<Api.AppBuilder> _appFactory = new();

    public HealthCheckCollectorTests() => AddAsyncDisposable(_appFactory);

    [Fact]
    public async Task Collector_CollectsReport_WhenApiStarts()
    {
        var interceptor = new ReportInterceptor();
        await using var sut = _appFactory.WithWebHostBuilder(builder => builder
            .UseRandomJwtSecret()
            .UseSetting("HealthChecksUI:HealthChecks:SampleCheck:Uri", "http://localhost/health")
            .ConfigureTestServices(services => services
                .AddSingleton<IHealthCheckCollectorInterceptor>(interceptor)
                .ConfigureDbContext<HealthChecksDb>(static options => options.UseInMemoryDatabase(nameof(HealthCheckCollectorTests)))
                .AddHttpClient("health-checks")
                .ConfigurePrimaryHttpMessageHandler(static sp => ((TestServer)sp.GetRequiredService<IServer>()).CreateHandler())));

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
