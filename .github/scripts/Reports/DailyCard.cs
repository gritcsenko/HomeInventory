using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws a legend and bars for each of the last 30 days on a card.</summary>
/// <param name="card">The card to draw on.</param>
public sealed class DailyCard(Card card)
{
    private const double _firstLegendY = 16;
    private const double _legendLineHeight = 14;
    private const int _legendLines = 3;
    private const double _barsTop = _firstLegendY + ((_legendLines - 1) * _legendLineHeight) + 8;
    private const double _barsBottom = 114;

    private readonly Card _card = card;

    public IEnumerable<XElement> Draw(string title, Color color, IEnumerable<(string Name, Color Color)> legend, params IEnumerable<XElement> days) =>
        _card.Draw(title, new(10, 24), color,
        [
            .. legend.Select((item, index) => _card.DrawTextAtRight($"● {item.Name}", new(10, _firstLegendY + (index * _legendLineHeight)), 11, item.Color)),
            .. days,
        ]);

    /// <summary>Draws bars that grow up from a line at the bottom.</summary>
    public IEnumerable<XElement> DrawUp(MonthlyActivity activity, Color color)
    {
        const double zero = _barsBottom - 1;
        var scale = new LogScale(activity.All.Max(), zero - _barsTop);
        var bars = new DailyBars(_card, scale, zero, VerticalDirection.Up);
        return [.. DailyBars.DrawZero(_card, zero), .. bars.DrawAxis(), .. bars.Draw(activity, color)];
    }

    /// <summary>Draws bars that grow up and down from a line in the middle, on the same scale.</summary>
    public IEnumerable<XElement> DrawUpAndDown(MonthlyActivity up, Color upColor, MonthlyActivity down, Color downColor)
    {
        const double height = (_barsBottom - _barsTop) / 2;
        const double zero = _barsTop + height;
        var scale = new LogScale(Math.Max(up.All.Max(), down.All.Max()), height);
        var upBars = new DailyBars(_card, scale, zero, VerticalDirection.Up);
        var downBars = new DailyBars(_card, scale, zero, VerticalDirection.Down);
        return
        [
            .. DailyBars.DrawZero(_card, zero),
            .. upBars.DrawAxis(),
            .. downBars.DrawAxis(),
            .. upBars.Draw(up, upColor),
            .. downBars.Draw(down, downColor),
        ];
    }
}
