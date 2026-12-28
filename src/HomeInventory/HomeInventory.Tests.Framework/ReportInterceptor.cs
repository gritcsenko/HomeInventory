using HealthChecks.UI.Core;
using HealthChecks.UI.Core.HostedService;
using HealthChecks.UI.Data;

namespace HomeInventory.Tests.Framework;

public sealed class ReportInterceptor : IHealthCheckCollectorInterceptor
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
