using HealthChecks.UI.Core;
using HealthChecks.UI.Core.HostedService;
using HealthChecks.UI.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeInventory.Tests.Framework;

/// <summary>
/// Hosts the API in memory. The health checks UI polls that in-memory server and keeps its results in a database of its own.
/// The API collects a health report as soon as it starts, so disposal waits for that report first.
/// </summary>
public class ApiFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
{
    private static readonly TimeSpan _collectionTimeout = TimeSpan.FromSeconds(30);
    private readonly List<Task<UIHealthReport>> _collections = [];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var healthChecksDatabaseName = Guid.NewGuid().ToString();
        builder
            .UseSetting("HealthChecksUI:HealthChecks:SampleCheck:Uri", "http://localhost/health")
            .ConfigureServices(services => services
                .AddSingleton<ReportInterceptor>()
                .AddSingleton<IHealthCheckCollectorInterceptor>(static sp => sp.GetRequiredService<ReportInterceptor>())
                .ConfigureDbContext<HealthChecksDb>(options => options.UseInMemoryDatabase(healthChecksDatabaseName))
                .AddHttpClient("health-checks")
                .ConfigurePrimaryHttpMessageHandler(static sp => ((TestServer)sp.GetRequiredService<IServer>()).CreateHandler()));
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        _collections.Add(host.Services.GetRequiredService<ReportInterceptor>().Collected);
        return host;
    }

    public override async ValueTask DisposeAsync()
    {
        await Task.WhenAll(_collections).WaitAsync(_collectionTimeout);
        await base.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
