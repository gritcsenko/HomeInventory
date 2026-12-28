using HealthChecks.UI.Core.HostedService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HomeInventory.Web;

/// <summary>
/// Collects reports for the health checks UI. The host waits for a running collection before it stops,
/// which the collector service of AspNetCore.HealthChecks.UI does not support.
/// </summary>
internal sealed class HealthReportCollectionService(IServiceScopeFactory scopeFactory, IConfiguration configuration, IHostApplicationLifetime lifetime, ILogger<HealthReportCollectionService> logger) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly IHostApplicationLifetime _lifetime = lifetime;
    private readonly ILogger _logger = logger;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(configuration.GetRequiredSection("HealthChecksUI:EvaluationTimeInSeconds").Get<int>());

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
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<IHealthCheckReportCollector>().Collect(cancellationToken);
        }
#pragma warning disable CA1031 // A failed collection must not stop the API
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
#pragma warning restore CA1031
        {
            _logger.HealthReportCollectionFailed(exception);
        }
    }
}
