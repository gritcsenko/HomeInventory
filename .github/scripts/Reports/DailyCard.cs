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

    /// <summary>Draws opened items up and closed items down from a line in the middle, with their daily and running differences over them.</summary>
    public IEnumerable<XElement> DrawUpAndDown(OpenedAndClosed activity, Color openedColor, Color closedColor)
    {
        const double height = (_barsBottom - _barsTop) / 2;
        const double zero = _barsTop + height;
        const double differencesY = 40;
        var (opened, closed) = activity;
        var max = opened.All.Concat(closed.All).Concat(activity.RunningDifferences.Select(Math.Abs)).Max();
        var scale = new LogScale(max, height);
        var openedBars = new DailyBars(_card, scale, zero, VerticalDirection.Up);
        var closedBars = new DailyBars(_card, scale, zero, VerticalDirection.Down);
        return
        [
            .. DailyBars.DrawZero(_card, zero),
            .. openedBars.DrawAxis(),
            .. closedBars.DrawAxis(),
            .. openedBars.Draw(opened, openedColor),
            .. closedBars.Draw(closed, closedColor),
            _card.DrawText("● Daily", new(10, differencesY), 11, Palette.Green),
            _card.DrawText("● Running", new(58, differencesY), 11, Palette.Orange),
            _card.DrawLine(activity.RunningDifferences.Select(Place), Palette.Orange),
            .. DrawDailyDifferences(),
        ];

        IEnumerable<XElement> DrawDailyDifferences()
        {
            foreach (var (day, (openedCount, closedCount)) in opened.All.Zip(closed.All).Index())
            {
                if (openedCount + closedCount > 0)
                {
                    yield return _card.DrawDot(Place(openedCount - closedCount, day), Palette.Green);
                }
            }
        }

        Position Place(int difference, int day) =>
            new(DailyBars.GetMiddle(day), (zero - (Math.Sign(difference) * scale.GetDistance(Math.Abs(difference)))).RoundTo(10));
    }
}
