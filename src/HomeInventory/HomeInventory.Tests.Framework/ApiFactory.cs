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
/// </summary>
public class ApiFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
{
    private readonly List<IHost> _hosts = [];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var healthChecksDatabaseName = Guid.NewGuid().ToString();
        builder
            .UseSetting("HealthChecksUI:HealthChecks:SampleCheck:Uri", "http://localhost/health")
            .ConfigureServices(services => services
                .ConfigureDbContext<HealthChecksDb>(options => options.UseInMemoryDatabase(healthChecksDatabaseName))
                .AddHttpClient("health-checks")
                .ConfigurePrimaryHttpMessageHandler(static sp => ((TestServer)sp.GetRequiredService<IServer>()).CreateHandler()));
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        _hosts.Add(host);
        return host;
    }

    public override async ValueTask DisposeAsync()
    {
        foreach (var host in _hosts)
        {
            await host.StopAsync();
        }

        _hosts.Clear();
        await base.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
