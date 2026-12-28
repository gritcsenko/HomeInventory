using HealthChecks.ApplicationStatus.DependencyInjection;
using HealthChecks.UI.Client;
using HealthChecks.UI.Core.HostedService;
using HomeInventory.Application;
using HomeInventory.Modules.Interfaces;
using HomeInventory.Web.Configuration;
using HomeInventory.Web.Framework;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeInventory.Web;

public sealed class WebHealthCheckModule : BaseModule
{
    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        // https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/monitor-app-health
        // https://docs.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-6.0
        context.Services
            .AddHealthChecks()
            .AddApplicationStatus();
        context.Services
            .AddHealthChecksUI(static settings => settings
                .ConfigureApiEndpointHttpclient(static (_, client) => client.Timeout = TimeSpan.FromMilliseconds(500)))
            .AddInMemoryStorage();
        ReplaceCollectorService(context.Services);
    }

    public override async Task BuildAppAsync(IModuleBuildContext context, CancellationToken cancellationToken = default)
    {
        await base.BuildAppAsync(context: context, cancellationToken: cancellationToken);

        context.EndpointRouteBuilder
            .MapHealthChecks(pattern: "/health", options: new()
            {
                Predicate = static _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            });
        context.EndpointRouteBuilder
            .MapHealthChecks(pattern: "/health/ready", options: new()
            {
                Predicate = static x => x.Tags.Contains(item: HealthCheckTags.Ready),
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            });
        context.EndpointRouteBuilder
            .MapHealthChecks(pattern: "/health/live", options: new()
            {
                Predicate = static _ => false,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            });
        context.ApplicationBuilder
            .UseHealthChecksUI();
    }

    private static void ReplaceCollectorService(IServiceCollection services)
    {
        var libraryService = typeof(IHealthCheckReportCollector).Assembly.GetType("HealthChecks.UI.Core.HostedService.HealthCheckCollectorHostedService", throwOnError: true);
        services.Remove(services.Single(d => d.ServiceType == typeof(IHostedService) && d.ImplementationType == libraryService));
        services.AddOptionsWithValidator<HealthReportOptions>();
        services.AddHostedService<HealthReportCollectionService>();
    }
}
