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

    public override async ValueTask DisposeAsync()
    {
        var host = Services.GetRequiredService<IHost>();
        await host.StopAsync();
        await base.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
