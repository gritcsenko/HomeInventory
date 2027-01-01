using Microsoft.AspNetCore.Routing.Patterns;

namespace HomeInventory.Web.Framework;

public static class RoutePatterns
{
    public static RoutePattern FromSegments(params IEnumerable<string> segments) =>
        segments
            .Select(static segment => RoutePatternFactory.Parse(segment))
            .Aggregate(RoutePatternFactory.Parse(""), RoutePatternFactory.Combine);
}
