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
        return Svg.Create(new(_width + LabelsWidth, Height), $"Lines {latest.Lines}%, branches {latest.Branches}%",
            _scale.Tens.SelectMany(DrawMark),
            _ticks.SelectMany(DrawTick),
            DrawText("UTC", new(_markLabelX, _tickLabelY), TextAnchor.End),
            DrawLine(static build => build.Lines, Palette.Green),
            DrawLine(static build => build.Branches, Palette.Purple),
            DrawLabels(_points.First(), -8, TextAnchor.End, static build => ($"{build.Lines}%", $"{build.Branches}%")),
            DrawLabels(last, 8, TextAnchor.Start, static build => ($"Lines {build.Lines}%", $"Branches {build.Branches}%"))).SansSerif().FontSize(11);
    }

    private IEnumerable<XElement> DrawLabels(CoveragePoint point, double offset, TextAnchor anchor, Func<BuildCoverage, (string Lines, string Branches)> format)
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
            Svg.Line(new(_left, y), new(_left + _width, y)).Stroke(Palette.Gray).StrokeOpacity(0.3),
            DrawText($"{percent}%", new(_markLabelX, y + _baselineShift), TextAnchor.End),
        ];
    }

    private static IEnumerable<XElement> DrawTick(CoverageTick tick)
    {
        var x = _left + tick.X;
        yield return Svg.Line(new(x, PercentScale.Bottom), new(x, PercentScale.Bottom + 4)).Stroke(Palette.Gray);
        if (tick.Label is { } label)
        {
            yield return DrawText(label, new(x, _tickLabelY), TextAnchor.Middle);
        }
    }

    private static XElement DrawText(string text, Position position, TextAnchor anchor, int weight = 400) =>
        Svg.Text(text, position).Fill(Palette.Text).Anchor(anchor).FontWeight(weight);

    private IEnumerable<XElement> DrawLine(Func<BuildCoverage, double> percent, Color color)
    {
        return
        [
            Svg.Polyline(_points.Select(Place)).NoFill().Stroke(color).StrokeWidth(2).RoundJoins(),
            DrawEnd(Place(_points.First()), color),
            DrawEnd(Place(_points.Last()), color),
        ];

        Position Place(CoveragePoint point) => new(_left + point.X, _scale.Y(percent(point.Build)));
    }

    private static XElement DrawEnd(Position position, Color color) =>
        Svg.Circle(position, 4).Fill(color);
}
