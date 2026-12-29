using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the code coverage of builds as an SVG line chart, oldest first.</summary>
public static class CoverageHistory
{
    private const int Left = 84;
    private const int MarkLabelX = 32;
    private const int TickLabelY = PercentScale.Bottom + 24;
    private const string LinesColor = Palette.Green;
    private const string BranchesColor = Palette.Purple;

    /// <summary>Draws up to 25 builds with equal steps between them.</summary>
    public static XElement DrawByBuild(IEnumerable<BuildCoverage> builds)
    {
        const int step = 20;
        Point[] points = [.. builds.OrderBy(static build => build.Time).Select(static (build, index) => new Point(Left + (index * step), build))];
        return Draw(points, points.Select(static (point, index) => new Tick(point.X, index % 6 == 0 ? $"{point.Build.Time:MMM d, HH:mm}" : null)), Left + (24 * step));
    }

    /// <summary>Draws the last 30 days. A day without a build has the coverage of the last build before it.</summary>
    public static XElement DrawByDay(IEnumerable<BuildCoverage> builds, DateTimeOffset now)
    {
        const int step = 21;
        const int lastDay = 29;
        var ordered = builds.OrderBy(static build => build.Time).ToArray();
        Point[] points =
        [
            .. from day in Enumerable.Range(0, lastDay + 1)
               from build in ordered.Where(build => lastDay - Math.Floor((now - build.Time).TotalDays) <= day).TakeLast(1)
               select new Point(Left + (day * step), build),
        ];
        var ticks = Enumerable.Range(0, lastDay + 1)
            .Select(day => new Tick(Left + (day * step), (lastDay - day) % 7 == 0 ? $"{now.AddDays(day - lastDay):MMM d}" : null));
        return Draw(points, ticks, Left + (lastDay * step));
    }

    private static XElement Draw(Point[] points, IEnumerable<Tick> ticks, int right)
    {
        var latest = points[^1].Build;
        var scale = new PercentScale([.. points.SelectMany(static point => new[] { point.Build.Lines, point.Build.Branches })]);
        return Svg.Image(right + 106, 120, $"Lines {latest.Lines}%, branches {latest.Branches}%", [("font-family", "sans-serif"), ("font-size", 11)],
            scale.Tens.SelectMany(percent => DrawMark(percent, scale.Y(percent), right)),
            ticks.SelectMany(DrawTick),
            DrawText("UTC", MarkLabelX, TickLabelY, "end"),
            DrawLine(points.Select(point => (point.X, scale.Y(point.Build.Lines))), LinesColor),
            DrawLine(points.Select(point => (point.X, scale.Y(point.Build.Branches))), BranchesColor),
            DrawLabels(points[0], scale, -8, "end", static build => ($"{build.Lines}%", $"{build.Branches}%")),
            DrawLabels(points[^1], scale, 8, "start", static build => ($"Lines {build.Lines}%", $"Branches {build.Branches}%")));
    }

    private static IEnumerable<XElement> DrawLabels(Point point, PercentScale scale, int offset, string anchor, Func<BuildCoverage, (string Lines, string Branches)> format)
    {
        var (lines, branches) = format(point.Build);
        var (linesY, branchesY) = MoveApart(scale.Y(point.Build.Lines) + 4, scale.Y(point.Build.Branches) + 4);
        return
        [
            DrawText(lines, point.X + offset, linesY, anchor, 600),
            DrawText(branches, point.X + offset, branchesY, anchor, 600),
        ];
    }

    private static (double Lines, double Branches) MoveApart(double lines, double branches)
    {
        const double labelHeight = 13;
        if (Math.Abs(lines - branches) >= labelHeight)
        {
            return (lines, branches);
        }

        var middle = (lines + branches) / 2;
        var upper = (middle - (labelHeight / 2)).RoundToTenth();
        var lower = (middle + (labelHeight / 2)).RoundToTenth();
        return lines <= branches ? (upper, lower) : (lower, upper);
    }

    private static IEnumerable<XElement> DrawMark(double percent, double y, int right) =>
    [
        Svg.Element("line", [("x1", Left), ("y1", y), ("x2", right), ("y2", y), ("stroke", Palette.Gray), ("stroke-opacity", 0.3)]),
        DrawText($"{percent}%", MarkLabelX, y + 4, "end"),
    ];

    private static IEnumerable<XElement> DrawTick(Tick tick)
    {
        yield return Svg.Element("line", [("x1", tick.X), ("y1", PercentScale.Bottom), ("x2", tick.X), ("y2", PercentScale.Bottom + 4), ("stroke", Palette.Gray)]);
        if (tick.Label is { } label)
        {
            yield return DrawText(label, tick.X, TickLabelY, "middle");
        }
    }

    private static XElement DrawText(string text, int x, double y, string anchor, int weight = 400) =>
        Svg.Element("text", [("x", x), ("y", y), ("fill", Palette.Text), ("text-anchor", anchor), ("font-weight", weight)], text);

    private static IEnumerable<XElement> DrawLine(IEnumerable<(int X, double Y)> line, string color)
    {
        var points = line.ToArray();
        return
        [
            Svg.Element("polyline", [("points", string.Join(' ', points.Select(static p => $"{p.X},{p.Y}"))), ("fill", "none"), ("stroke", color), ("stroke-width", 2), ("stroke-linejoin", "round")]),
            DrawEnd(points[0], color),
            DrawEnd(points[^1], color),
        ];
    }

    private static XElement DrawEnd((int X, double Y) point, string color) =>
        Svg.Element("circle", [("cx", point.X), ("cy", point.Y), ("r", 4), ("fill", color)]);

    private readonly record struct Point(int X, BuildCoverage Build);

    private readonly record struct Tick(int X, string? Label);
}
