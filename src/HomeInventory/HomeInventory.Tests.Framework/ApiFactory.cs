using HealthChecks.UI.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Framework;

/// <summary>
/// Hosts the API in memory. The health checks UI polls that in-memory server and keeps its results in a database of its own.
/// </summary>
public class ApiFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
{
    private readonly string _healthChecksDatabaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder
            .UseSetting("HealthChecksUI:HealthChecks:SampleCheck:Uri", "http://localhost/health")
            .ConfigureServices(services => services
                .ConfigureDbContext<HealthChecksDb>(options => options.UseInMemoryDatabase(_healthChecksDatabaseName))
                .AddHttpClient("health-checks")
                .ConfigurePrimaryHttpMessageHandler(static sp => ((TestServer)sp.GetRequiredService<IServer>()).CreateHandler()));
}
