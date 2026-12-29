using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws a legend and bars for each of the last 30 days on a card.</summary>
/// <param name="card">The card to draw on.</param>
/// <param name="max">The number of contributions that has the highest bar.</param>
public sealed class DailyCard(Card card, int max)
{
    private const double _legendLineHeight = 14;
    private const double _dayWidth = 8;
    private const double _maxBarHeight = 72;
    private const double _bottom = 119;

    private readonly Card _card = card;
    private readonly int _max = max;

    public IEnumerable<XElement> Draw(string title, Color color, IEnumerable<(string Name, Color Color)> legend, params IEnumerable<XElement> days) =>
        _card.Draw(title, new(10, 24), color,
        [
            .. legend.Select((item, index) => _card.DrawTextAtRight($"● {item.Name}", 16 + (index * _legendLineHeight), 11, item.Color)),
            .. days,
        ]);

    /// <summary>Draws a bar for each day, with bots stacked on top of people.</summary>
    public IEnumerable<XElement> DrawDays(MonthlyActivity activity, double x, double barWidth, Color color)
    {
        foreach (var (day, (peopleCount, botsCount)) in activity.People.Zip(activity.Bots).Index())
        {
            var barX = x + (day * _dayWidth);
            var people = (double)peopleCount / _max * _maxBarHeight;
            var bots = (double)botsCount / _max * _maxBarHeight;
            if (people > 0)
            {
                yield return _card.DrawBar(new(barX, _bottom - people), new(barWidth, people), color);
            }

            if (bots > 0)
            {
                yield return _card.DrawBar(new(barX, _bottom - people - bots), new(barWidth, bots), Palette.Bots);
            }
        }
    }
}
