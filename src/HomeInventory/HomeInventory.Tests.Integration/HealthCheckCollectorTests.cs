using System.Diagnostics.CodeAnalysis;
using HealthChecks.UI.Core;
using HealthChecks.UI.Core.HostedService;
using HealthChecks.UI.Data;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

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
        var interceptor = new ReportInterceptor();
        await using var sut = _appFactory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<IHealthCheckCollectorInterceptor>(interceptor)));

        sut.StartServer();

        var report = await interceptor.Collected.WaitAsync(_collectionTimeout, Cancellation.Token);
        report.Should().NotBeNull();
    }

    [Theory]
    [InlineData(300)]
    [InlineData(Timeout.Infinite)]
    public async Task Collector_FinishesRunningCollection_WhenApiStops(int checkMilliseconds)
    {
        var interceptor = new ReportInterceptor();
        var slowCheck = new SlowHealthCheck(TimeSpan.FromMilliseconds(checkMilliseconds));
        await using var sut = _appFactory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services
                .AddSingleton<IHealthCheckCollectorInterceptor>(interceptor)
                .AddHealthChecks()
                .AddCheck("slow", slowCheck)));
        sut.StartServer();
        await slowCheck.Started.WaitAsync(_collectionTimeout, Cancellation.Token);

        await sut.DisposeAsync();

        interceptor.Collected.IsCompletedSuccessfully.Should().BeTrue();
    }

    private sealed class SlowHealthCheck(TimeSpan duration) : IHealthCheck
    {
        private readonly TimeSpan _duration = duration;
        private readonly TaskCompletionSource _started = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Started => _started.Task;

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            _started.TrySetResult();
            await Task.Delay(_duration, cancellationToken);
            return HealthCheckResult.Healthy();
        }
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
