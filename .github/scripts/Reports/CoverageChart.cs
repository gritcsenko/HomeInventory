using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A line chart of line and branch coverage. The horizontal positions start at the left end of the lines.</summary>
public sealed class CoverageChart(IReadOnlyCollection<CoveragePoint> points, IReadOnlyCollection<CoverageTick> ticks, double width)
{
    public const double Height = _tickLabelY + 6;

    /// <summary>The width of the labels on both sides of the lines.</summary>
    public const double LabelsWidth = _left + 106;

    private const double _left = 84;
    private const double _markLabelX = 32;
    private const double _baselineShift = 4;
    private const int _bold = 600;
    private const double _tickLabelY = PercentScale.Bottom + 24;

    private readonly IReadOnlyCollection<CoveragePoint> _points = points;
    private readonly IReadOnlyCollection<CoverageTick> _ticks = ticks;
    private readonly double _width = width;
    private readonly PercentScale _scale = new([.. points.SelectMany(static point => new[] { point.Build.Lines, point.Build.Branches })]);

    public XElement Draw()
    {
        var last = _points.Last();
        var latest = last.Build;
        return Svg.Image(new(_width + LabelsWidth, Height), $"Lines {latest.Lines}%, branches {latest.Branches}%", [("font-family", "sans-serif"), ("font-size", 11)],
            _scale.Tens.SelectMany(DrawMark),
            _ticks.SelectMany(DrawTick),
            DrawText("UTC", new(_markLabelX, _tickLabelY), "end"),
            DrawLine(static build => build.Lines, Palette.Green),
            DrawLine(static build => build.Branches, Palette.Purple),
            DrawLabels(_points.First(), -8, "end", static build => ($"{build.Lines}%", $"{build.Branches}%")),
            DrawLabels(last, 8, "start", static build => ($"Lines {build.Lines}%", $"Branches {build.Branches}%")));
    }

    private IEnumerable<XElement> DrawLabels(CoveragePoint point, double offset, string anchor, Func<BuildCoverage, (string Lines, string Branches)> format)
    {
        var (lines, branches) = format(point.Build);
        var (linesY, branchesY) = MoveApart(_scale.Y(point.Build.Lines) + _baselineShift, _scale.Y(point.Build.Branches) + _baselineShift);
        return
        [
            DrawText(lines, new(_left + point.X + offset, linesY), anchor, _bold),
            DrawText(branches, new(_left + point.X + offset, branchesY), anchor, _bold),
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
        var upper = (middle - (labelHeight / 2)).RoundTo(10);
        var lower = (middle + (labelHeight / 2)).RoundTo(10);
        return lines <= branches ? (upper, lower) : (lower, upper);
    }

    private IEnumerable<XElement> DrawMark(double percent)
    {
        var y = _scale.Y(percent);
        return
        [
            Svg.Element("line", [("x1", _left), ("y1", y), ("x2", _left + _width), ("y2", y), ("stroke", Palette.Gray), ("stroke-opacity", 0.3)]),
            DrawText($"{percent}%", new(_markLabelX, y + _baselineShift), "end"),
        ];
    }

    private static IEnumerable<XElement> DrawTick(CoverageTick tick)
    {
        var x = _left + tick.X;
        yield return Svg.Element("line", [("x1", x), ("y1", PercentScale.Bottom), ("x2", x), ("y2", PercentScale.Bottom + 4), ("stroke", Palette.Gray)]);
        if (tick.Label is { } label)
        {
            yield return DrawText(label, new(x, _tickLabelY), "middle");
        }
    }

    private static XElement DrawText(string text, Position position, string anchor, int weight = 400) =>
        Svg.Element("text", [.. position.ToAttributes(), ("fill", Palette.Text), ("text-anchor", anchor), ("font-weight", weight)], text);

    private IEnumerable<XElement> DrawLine(Func<BuildCoverage, double> percent, Color color)
    {
        return
        [
            Svg.Element("polyline", [("points", string.Join(' ', _points.Select(Place).Select(static p => $"{p.X},{p.Y}"))), ("fill", "none"), ("stroke", color), ("stroke-width", 2), ("stroke-linejoin", "round")]),
            DrawEnd(Place(_points.First()), color),
            DrawEnd(Place(_points.Last()), color),
        ];

        Position Place(CoveragePoint point) => new(_left + point.X, _scale.Y(percent(point.Build)));
    }

    private static XElement DrawEnd(Position position, Color color) =>
        Svg.Element("circle", [("cx", position.X), ("cy", position.Y), ("r", 4), ("fill", color)]);
}
