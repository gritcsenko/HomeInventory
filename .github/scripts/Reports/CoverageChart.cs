using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A line chart of line and branch coverage. The horizontal positions start at the left end of the lines.</summary>
public sealed class CoverageChart(IReadOnlyList<CoveragePoint> points, IReadOnlyCollection<CoverageTick> ticks, int width)
{
    private const int Left = 84;
    private const int MarkLabelX = 32;
    private const int TickLabelY = PercentScale.Bottom + 24;

    private readonly PercentScale _scale = new([.. points.SelectMany(static point => new[] { point.Build.Lines, point.Build.Branches })]);

    public XElement Draw()
    {
        var latest = points[^1].Build;
        return Svg.Image(Left + width + 106, 120, $"Lines {latest.Lines}%, branches {latest.Branches}%", [("font-family", "sans-serif"), ("font-size", 11)],
            _scale.Tens.SelectMany(DrawMark),
            ticks.SelectMany(DrawTick),
            DrawText("UTC", MarkLabelX, TickLabelY, "end"),
            DrawLine(static build => build.Lines, Palette.Green),
            DrawLine(static build => build.Branches, Palette.Purple),
            DrawLabels(points[0], -8, "end", static build => ($"{build.Lines}%", $"{build.Branches}%")),
            DrawLabels(points[^1], 8, "start", static build => ($"Lines {build.Lines}%", $"Branches {build.Branches}%")));
    }

    private IEnumerable<XElement> DrawLabels(CoveragePoint point, int offset, string anchor, Func<BuildCoverage, (string Lines, string Branches)> format)
    {
        var (lines, branches) = format(point.Build);
        var (linesY, branchesY) = MoveApart(_scale.Y(point.Build.Lines) + 4, _scale.Y(point.Build.Branches) + 4);
        return
        [
            DrawText(lines, Left + point.X + offset, linesY, anchor, 600),
            DrawText(branches, Left + point.X + offset, branchesY, anchor, 600),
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

    private IEnumerable<XElement> DrawMark(double percent)
    {
        var y = _scale.Y(percent);
        return
        [
            Svg.Element("line", [("x1", Left), ("y1", y), ("x2", Left + width), ("y2", y), ("stroke", Palette.Gray), ("stroke-opacity", 0.3)]),
            DrawText($"{percent}%", MarkLabelX, y + 4, "end"),
        ];
    }

    private static IEnumerable<XElement> DrawTick(CoverageTick tick)
    {
        var x = Left + tick.X;
        yield return Svg.Element("line", [("x1", x), ("y1", PercentScale.Bottom), ("x2", x), ("y2", PercentScale.Bottom + 4), ("stroke", Palette.Gray)]);
        if (tick.Label is { } label)
        {
            yield return DrawText(label, x, TickLabelY, "middle");
        }
    }

    private static XElement DrawText(string text, int x, double y, string anchor, int weight = 400) =>
        Svg.Element("text", [("x", x), ("y", y), ("fill", Palette.Text), ("text-anchor", anchor), ("font-weight", weight)], text);

    private IEnumerable<XElement> DrawLine(Func<BuildCoverage, double> percent, string color)
    {
        (int X, double Y)[] line = [.. points.Select(point => (Left + point.X, _scale.Y(percent(point.Build))))];
        return
        [
            Svg.Element("polyline", [("points", string.Join(' ', line.Select(static p => $"{p.X},{p.Y}"))), ("fill", "none"), ("stroke", color), ("stroke-width", 2), ("stroke-linejoin", "round")]),
            DrawEnd(line[0], color),
            DrawEnd(line[^1], color),
        ];
    }

    private static XElement DrawEnd((int X, double Y) point, string color) =>
        Svg.Element("circle", [("cx", point.X), ("cy", point.Y), ("r", 4), ("fill", color)]);
}

public readonly record struct CoveragePoint(int X, BuildCoverage Build);

public readonly record struct CoverageTick(int X, string? Label);
