using HealthChecks.UI.Core.HostedService;
using HomeInventory.Web.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace HomeInventory.Web;

/// <summary>
/// Collects reports for the health checks UI. The host waits for a running collection before it stops,
/// which the collector service of AspNetCore.HealthChecks.UI does not support.
/// </summary>
internal sealed class HealthReportCollectionService(IServiceScopeFactory scopeFactory, IOptions<HealthReportOptions> optionsAccessor, IHostApplicationLifetime lifetime) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly IHostApplicationLifetime _lifetime = lifetime;
    private readonly TimeSpan _interval = optionsAccessor.Value.Interval;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var stopping = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, _lifetime.ApplicationStopping);
        await WaitForApplicationStartAsync(stopping.Token);

        using var timer = new PeriodicTimer(_interval);
        do
        {
            await CollectAsync(stopping.Token);
        }
        while (await timer.WaitForNextTickAsync(stopping.Token));
    }

    private async Task WaitForApplicationStartAsync(CancellationToken cancellationToken)
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var registration = _lifetime.ApplicationStarted.Register(started.SetResult);
        await started.Task.WaitAsync(cancellationToken);
    }

    private async Task CollectAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IHealthCheckReportCollector>().Collect(cancellationToken);
    }
}
