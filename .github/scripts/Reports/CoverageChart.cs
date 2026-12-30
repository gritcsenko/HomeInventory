using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A line chart of line, branch and method coverage. The horizontal positions start at the left end of the lines.</summary>
public sealed class CoverageChart(IReadOnlyCollection<CoveragePoint> points, IReadOnlyCollection<CoverageTick> ticks, double width, CoverageAxis axis)
{
    public const double Height = _tickLabelY + 6;

    /// <summary>The width of the labels on both sides of the lines.</summary>
    public const double LabelsWidth = _left + 106;

    private const double _left = 84;
    private const double _markLabelX = 32;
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
    private readonly CoverageAxis _axis = axis;
    private readonly PercentScale _scale = new([.. points.SelectMany(static point => _series.Select(series => series.Percent(point.Build)))]);

    public XElement Draw()
    {
        var last = _points.Last();
        var latest = last.Build;
        return Svg.Create(new(_width + LabelsWidth, Height), $"Lines {latest.Lines}%, branches {latest.Branches}%, methods {latest.Methods}%",
            _scale.Tens.SelectMany(DrawMark),
            _ticks.SelectMany(DrawTick),
            DrawText(_axis.Name, new(_axis.Right, _tickLabelY), TextAnchor.End),
            _series.SelectMany(DrawLine),
            DrawLabels(_points.First(), -8, TextAnchor.End, static (_, percent) => $"{percent}%"),
            DrawLabels(last, 8, TextAnchor.Start, static (name, percent) => $"{name} {percent}%")).SansSerif().FontSize(_fontSize);
    }

    private IEnumerable<XElement> DrawLabels(CoveragePoint point, double offset, TextAnchor anchor, Func<string, double, string> format)
    {
        var labels = _series
            .Select(series => (series.Name, Percent: series.Percent(point.Build)))
            .OrderByDescending(static label => label.Percent)
            .AsReadOnly();
        return labels.Zip(
            MoveApart(labels.Select(label => _scale.Y(label.Percent) + _baselineShift)),
            (label, y) => DrawText(format(label.Name, label.Percent), new(_left + point.X + offset, y), anchor, _bold));
    }

    /// <summary>Moves labels that would overlap as little as possible, and keeps them between the top of the image and the labels of the ticks.</summary>
    private static IEnumerable<double> MoveApart(IEnumerable<double> fromTopToBottom)
    {
        const double labelHeight = 13;

        // Without the heights of the labels above, labels overlap if a position is smaller than the one before it.
        // Such labels share the average of their positions.
        double[] positions = [.. fromTopToBottom.Select(static (y, index) => y - (index * labelHeight))];
        var lowest = _tickLabelY - (positions.Length * labelHeight);
        return positions.Select((_, index) =>
        {
            var shared = Enumerable.Range(0, index + 1).Max(first =>
                Enumerable.Range(index + 1, positions.Length - index).Min(end => positions[first..end].Average()));
            return (Math.Clamp(shared, _fontSize, lowest) + (index * labelHeight)).RoundTo(10);
        });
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
