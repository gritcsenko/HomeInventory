using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws a legend and bars for each of the last 30 days on a card.</summary>
/// <param name="card">The card to draw on.</param>
/// <param name="max">The number of contributions that has the highest bar.</param>
public sealed class DailyCard(Card card, int max)
{
    /// <summary>The width that the bars of a day can share.</summary>
    public const double BarWidth = _dayWidth - 1;

    private const double _dayWidth = 8;
    private const double _firstLegendY = 16;
    private const double _legendLineHeight = 14;
    private const int _legendLines = 3;
    private const double _barsTop = _firstLegendY + ((_legendLines - 1) * _legendLineHeight) + 3;

    private readonly Card _card = card;
    private readonly int _max = max;

    public IEnumerable<XElement> Draw(string title, Color color, IEnumerable<(string Name, Color Color)> legend, params IEnumerable<XElement> days) =>
        _card.Draw(title, new(10, 24), color,
        [
            .. legend.Select((item, index) => _card.DrawTextAtRight($"● {item.Name}", new(10, _firstLegendY + (index * _legendLineHeight)), 11, item.Color)),
            .. days,
        ]);

    /// <summary>Draws a bar for each day, with bots stacked on top of people.</summary>
    /// <param name="activity">The contributions of each day.</param>
    /// <param name="start">The bottom left corner of the first bar.</param>
    /// <param name="barWidth">The width of each bar.</param>
    /// <param name="color">The color of the contributions of people.</param>
    public IEnumerable<XElement> DrawDays(MonthlyActivity activity, Position start, double barWidth, Color color)
    {
        var maxBarHeight = start.Y - _barsTop;
        foreach (var (day, (peopleCount, botsCount)) in activity.People.Zip(activity.Bots).Index())
        {
            var barX = start.X + (day * _dayWidth);
            var people = (double)peopleCount / _max * maxBarHeight;
            var bots = (double)botsCount / _max * maxBarHeight;
            if (people > 0)
            {
                yield return _card.DrawBar(new(barX, start.Y - people), new(barWidth, people), color);
            }

            if (bots > 0)
            {
                yield return _card.DrawBar(new(barX, start.Y - people - bots), new(barWidth, bots), Palette.Bots);
            }
        }
    }
}
