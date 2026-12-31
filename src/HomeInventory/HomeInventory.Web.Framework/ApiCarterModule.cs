using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;

namespace HomeInventory.Web.Framework;

public abstract class ApiCarterModule : ICarterModule
{
    public const string Root = "api";

    private readonly Lazy<RoutePattern> _lazyGroupPrefix;

    protected ApiCarterModule() => _lazyGroupPrefix = new(() => RoutePatterns.FromSegments([Root, .. BasePath]));

    protected abstract IEnumerable<string> BasePath { get; }

    public RoutePattern GroupPrefix => _lazyGroupPrefix.Value;

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(GroupPrefix);

        AddRoutes(group);
    }

    protected abstract void AddRoutes(RouteGroupBuilder group);
}
