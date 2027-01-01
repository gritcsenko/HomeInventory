using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A line chart of line, branch and method coverage. The horizontal positions start at the left end of the lines.</summary>
public sealed class CoverageChart(IReadOnlyCollection<CoveragePoint> points, IReadOnlyCollection<CoverageTick> ticks, double width, CoverageAxis axis)
{
    public const double Height = _tickLabelY + 6;

    /// <summary>The width of the labels on both sides of the lines.</summary>
    public const double LabelsWidth = _left + _axisWidth + 106;

    private const double _left = 84;
    private const double _axisWidth = 40;
    private const double _markWidth = 4;
    private const double _baselineShift = 4;
    private const int _bold = 600;
    private const int _fontSize = 11;
    private const double _tickLabelY = PercentScale.Bottom + 24;

    private static readonly IReadOnlyCollection<CoverageSeries> _series =
    [
        new("Lines", Palette.Green, static build => build.Lines),
        new("Branches", Palette.Purple, static build => build.Branches),
        new("Methods", Palette.Pink, static build => build.Methods),
    ];

    private readonly IReadOnlyCollection<CoveragePoint> _points = points;
    private readonly IReadOnlyCollection<CoverageTick> _ticks = ticks;
    private readonly double _width = width;
    private readonly double _axisX = _left + width + 8;
    private readonly CoverageAxis _axis = axis;
    private readonly PercentScale _scale = new([.. points.SelectMany(static point => _series.Select(series => series.Percent(point.Build)))]);

    public XElement Draw()
    {
        var latest = _points.Last().Build;
        return Svg.Create(new(_width + LabelsWidth, Height), $"Lines {latest.Lines}%, branches {latest.Branches}%, methods {latest.Methods}%",
            Svg.Line(new(_axisX, PercentScale.Top), new(_axisX, PercentScale.Bottom)).Stroke(Palette.Gray),
            _scale.Marks.SelectMany(DrawMark),
            _ticks.SelectMany(DrawTick),
            DrawText(_axis.Name, new(_axis.Right, _tickLabelY), TextAnchor.End),
            _series.SelectMany(DrawLine),
            DrawStartLabels(),
            DrawLegend(latest)).SansSerif().FontSize(_fontSize);
    }

    private IEnumerable<XElement> DrawStartLabels()
    {
        var start = _points.First();
        var percents = _series.Select(series => series.Percent(start.Build)).OrderDescending().AsReadOnly();
        return percents.Zip(
            MoveApart(percents.Select(percent => _scale.Y(percent) + _baselineShift)),
            (percent, y) => DrawText($"{percent}%", new(_left + start.X - 8, y), TextAnchor.End, _bold));
    }

    /// <summary>Moves labels that would overlap as little as possible, and keeps them below the top of the image.</summary>
    private static IEnumerable<double> MoveApart(IEnumerable<double> fromTopToBottom)
    {
        const double labelHeight = 13;

        // Without the heights of the labels above, labels overlap if a position is smaller than the one before it.
        // Such labels share the average of their positions.
        double[] positions = [.. fromTopToBottom.Select(static (y, index) => y - (index * labelHeight))];
        return positions.Select((_, index) =>
        {
            var shared = Enumerable.Range(0, index + 1).Max(first =>
                Enumerable.Range(index + 1, positions.Length - index).Min(end => positions[first..end].Average()));
            return (Math.Max(shared, _fontSize) + (index * labelHeight)).RoundTo(10);
        });
    }

    private IEnumerable<XElement> DrawLegend(BuildCoverage latest)
    {
        const double lineHeight = 18;
        const double firstY = 32;
        var x = _axisX + _axisWidth + 4;
        return _series
            .Select(series => (series.Name, series.Color, Percent: series.Percent(latest)))
            .OrderByDescending(static item => item.Percent)
            .SelectMany((item, index) => DrawItem(item.Name, item.Color, item.Percent, firstY + (index * lineHeight)));

        IEnumerable<XElement> DrawItem(string name, Color color, double percent, double y) =>
        [
            DrawEnd(new(x, y), color),
            DrawText($"{name} {percent}%", new(x + 9, y + _baselineShift), TextAnchor.Start, _bold),
        ];
    }

    private IEnumerable<XElement> DrawMark(double percent)
    {
        var y = _scale.Y(percent);
        return
        [
            Svg.Line(new(_left, y), new(_left + _width, y)).Stroke(Palette.Gray).StrokeOpacity(0.3),
            Svg.Line(new(_axisX, y), new(_axisX + _markWidth, y)).Stroke(Palette.Gray),
            DrawText($"{percent}%", new(_axisX + _markWidth + 3, y + _baselineShift), TextAnchor.Start),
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

    private IEnumerable<XElement> DrawLine(CoverageSeries series)
    {
        return
        [
            Svg.Polyline(_points.Select(Place)).NoFill().Stroke(series.Color).StrokeWidth(2).RoundJoins(),
            DrawEnd(Place(_points.First()), series.Color),
            DrawEnd(Place(_points.Last()), series.Color),
        ];

        Position Place(CoveragePoint point) => new(_left + point.X, _scale.Y(series.Percent(point.Build)));
    }

    private static XElement DrawEnd(Position position, Color color) =>
        Svg.Circle(position, 4).Fill(color);
}
