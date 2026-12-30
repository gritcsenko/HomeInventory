using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the totals of the last 30 days and bars for each day on a card.</summary>
/// <param name="card">The card to draw on.</param>
public sealed class DailyCard(Card card)
{
    public const double Height = 200;

    private const double _titleY = 22;
    private const double _firstRowY = _titleY + 17;
    private const double _rowHeight = 14;
    private const int _rows = 3;
    private const double _barsTop = _firstRowY + ((_rows - 1) * _rowHeight) + 13;
    private const double _barsBottom = Height - 6;

    private readonly Card _card = card;

    /// <summary>Draws a row for each number, with its change from the 30 days before, and then the days.</summary>
    public IEnumerable<XElement> Draw(string title, Color color, IEnumerable<(string Name, Comparison Comparison, Color Color)> rows, params IEnumerable<XElement> days) =>
        _card.Draw(title, new(10, _titleY), color,
        [
            _card.DrawTextAtRight($"vs previous {MonthlyActivity.Days} days", new(10, _titleY), 11, Palette.Text),
            .. rows.SelectMany((row, index) => DrawRow(row.Name, row.Comparison, row.Color, _firstRowY + (index * _rowHeight))),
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
        const double legendY = _firstRowY + ((_rows - 1) * _rowHeight);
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
            _card.DrawText("● Bots", new(10, legendY), 11, Palette.Bots),
            _card.DrawText("Difference:", new(85, legendY), 11, Palette.Text),
            _card.DrawText("● Daily", new(150, legendY), 11, Palette.Green),
            _card.DrawTextAtRight("● Running", new(10, legendY), 11, Palette.Orange),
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

    private IEnumerable<XElement> DrawRow(string name, Comparison comparison, Color color, double y)
    {
        var (prefix, trendColor) = comparison.Change switch
        {
            > 0 => ("↑ +", Palette.Green),
            < 0 => ("↓ ", Palette.Red),
            _ => ("", Palette.Text),
        };
        var percent = comparison.ChangeInPercent is { } value ? $" ({value}%)" : "";
        return
        [
            _card.DrawText(name, new(10, y), 11, color),
            _card.DrawTextAtRight($"{comparison.Current}", new(_card.Width - 96, y), 11, color),
            _card.DrawTextAtRight($"{prefix}{comparison.Change}{percent}", new(10, y), 11, trendColor),
        ];
    }
}
