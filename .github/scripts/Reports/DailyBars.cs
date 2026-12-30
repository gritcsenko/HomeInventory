using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws a bar for each of the last 30 days on a logarithmic scale.</summary>
/// <param name="card">The card to draw on.</param>
/// <param name="scale">The scale of the heights of the bars.</param>
/// <param name="zero">The vertical position of the start of the scale.</param>
/// <param name="direction">The direction in which the bars grow.</param>
public sealed class DailyBars(Card card, LogScale scale, double zero, VerticalDirection direction)
{
    private const double _dayWidth = 7;
    private const double _left = 10;
    private const double _axisX = _left + (_dayWidth * MonthlyActivity.Days) + 2.5;
    private const double _markWidth = 4;

    private readonly Card _card = card;
    private readonly LogScale _scale = scale;
    private readonly double _zero = zero;
    private readonly VerticalDirection _direction = direction;

    /// <summary>Finds the horizontal position of the middle of a bar.</summary>
    public static double GetMiddle(int day) => _left + (day * _dayWidth) + ((_dayWidth - 1) / 2);

    /// <summary>Draws the bars. The total of a day sets the height of its bar, and people and bots divide the bar by their shares.</summary>
    public IEnumerable<XElement> Draw(MonthlyActivity activity, Color color)
    {
        const double gapAtZero = 1;
        foreach (var (day, (people, bots)) in activity.People.Zip(activity.Bots).Index())
        {
            var x = _left + (day * _dayWidth);
            var total = people + bots;
            if (people > 0)
            {
                yield return DrawBar(x, gapAtZero, GetEnd(people, total), color);
            }

            if (bots > 0)
            {
                yield return DrawBar(x, GetEnd(people, total), GetEnd(total, total), Palette.Bots);
            }
        }

        double GetEnd(int part, int total) => gapAtZero + ((_scale.GetDistance(total) - gapAtZero) * part / total);
    }

    /// <summary>Draws the axis at the right of the bars, with marks and the numbers that have room.</summary>
    public IEnumerable<XElement> DrawAxis()
    {
        const double smallestGap = 8;
        var lastNumber = 0.0;
        yield return _card.DrawBar(new(_axisX, Math.Min(_zero, GetY(_scale.Length))), new(1, _scale.Length), Palette.Gray, 0.5);
        foreach (var mark in _scale.Marks)
        {
            var distance = _scale.GetDistance(mark);
            var y = GetY(distance);
            yield return _card.DrawBar(new(_axisX, y - 0.5), new(_markWidth, 1), Palette.Gray);
            if (distance - lastNumber >= smallestGap)
            {
                lastNumber = distance;
                yield return DrawNumber(_card, mark, y);
            }
        }
    }

    /// <summary>Draws the line where the bars start, and its number.</summary>
    public static IEnumerable<XElement> DrawZero(Card card, double zero) =>
    [
        card.DrawBar(new(_left, zero - 0.5), new(_axisX + _markWidth - _left, 1), Palette.Gray, 0.5),
        DrawNumber(card, 0, zero),
    ];

    private static XElement DrawNumber(Card card, int number, double y) =>
        card.DrawText($"{number}", new(_axisX + _markWidth + 3, y + 3), 9, Palette.Text);

    private XElement DrawBar(double x, double start, double end, Color color) =>
        _card.DrawBar(new(x, Math.Min(GetY(start), GetY(end))), new(_dayWidth - 1, end - start), color);

    private double GetY(double distance) => _direction == VerticalDirection.Up ? _zero - distance : _zero + distance;
}
