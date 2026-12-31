using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;

namespace HomeInventory.Web.Framework;

public abstract class ApiCarterModule : ICarterModule
{
    private const string _root = "api";

    private readonly Lazy<RoutePattern> _lazyGroupPrefix;

    protected ApiCarterModule() => _lazyGroupPrefix = new(() => RoutePatterns.FromSegments(GetFullPath(BasePath)));

    protected abstract IEnumerable<string> BasePath { get; }

    public RoutePattern GroupPrefix => _lazyGroupPrefix.Value;

    public static IEnumerable<string> GetFullPath(params IEnumerable<string> segments) => [_root, .. segments];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(GroupPrefix);

        AddRoutes(group);
    }

    protected abstract void AddRoutes(RouteGroupBuilder group);
}
