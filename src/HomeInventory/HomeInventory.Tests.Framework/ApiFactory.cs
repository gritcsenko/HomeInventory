using HealthChecks.UI.Core.HostedService;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HomeInventory.Tests.Framework;

/// <summary>
/// Hosts the API in memory without collecting reports for the health checks UI.
/// </summary>
public class ApiFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder
            .UseRandomJwtSecret()
            .ConfigureServices(static services => services.AddSubstitute<IHealthCheckReportCollector>());
}
