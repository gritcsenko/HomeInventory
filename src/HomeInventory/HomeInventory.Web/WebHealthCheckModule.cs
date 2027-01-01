using HealthChecks.ApplicationStatus.DependencyInjection;
using HealthChecks.UI.Client;
using HomeInventory.Application;
using HomeInventory.Modules.Interfaces;
using HomeInventory.Web.Framework;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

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
    }

    public override async Task BuildAppAsync(IModuleBuildContext context, CancellationToken cancellationToken = default)
    {
        await base.BuildAppAsync(context: context, cancellationToken: cancellationToken);

        var root = context.EndpointRouteBuilder.MapGroup(RoutePatterns.FromSegments());
        root
            .MapHealthChecks(pattern: "health", options: new()
            {
                Predicate = static _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            });
        var health = root.MapGroup("health");
        health
            .MapHealthChecks(pattern: "ready", options: new()
            {
                Predicate = static x => x.Tags.Contains(item: HealthCheckTags.Ready),
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            });
        health
            .MapHealthChecks(pattern: "live", options: new()
            {
                Predicate = static _ => false,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            });
        context.ApplicationBuilder
            .UseHealthChecksUI();
    }
}
