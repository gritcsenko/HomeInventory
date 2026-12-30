using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws a row with a name, a bar and a number for each count on a card.</summary>
public sealed class BarsCard(Card card, double barX = 74)
{
    public const double HeaderHeight = 42;
    public const double RowHeight = 17;

    private const double _contentLeft = 10;
    private const double _firstRowY = HeaderHeight + 1.5;
    private const double _barHeight = 8;
    private const double _labelWidth = 68;
    private const double _trackOpacity = 0.15;

    private readonly Card _card = card;
    private readonly double _barX = barX;
    private readonly double _barWidth = card.Width - _labelWidth - barX;

    public IEnumerable<XElement> Draw(string title, Color color, IEnumerable<(string Name, int Count)> counts)
    {
        var rows = counts.AsReadOnly();
        var max = rows.Select(static row => row.Count).DefaultIfEmpty().Max();
        return _card.Draw(title, new(_contentLeft, 23.5), color,
            rows.SelectMany((row, index) => DrawRow(row.Name, row.Count, max, color, RowY(index))));
    }

    private IEnumerable<XElement> DrawRow(string name, int count, double max, Color color, double y)
    {
        var barPosition = new Position(_barX, y - _barHeight);
        var track = new Dimensions(_barWidth, _barHeight);
        return
        [
            _card.DrawText(name, new(_contentLeft, y), 11, Palette.Text),
            _card.DrawBar(barPosition, track, color, _trackOpacity),
            _card.DrawBar(barPosition, track with { Width = count / max * _barWidth }, color),
            _card.DrawTextAtRight($"{count}", new(10, y), 11, Palette.Text),
        ];
    }

    private static double RowY(int index) => _firstRowY + (index * RowHeight);
}
