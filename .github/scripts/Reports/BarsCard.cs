using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws a row with a name, a bar and a label for each value on a card.</summary>
public sealed class BarsCard(Card card, double nameX = 10, double barX = 74)
{
    private const double _firstRowY = 43.5;
    private const double _rowHeight = 17;
    private const double _barHeight = 8;
    private const double _barEnd = 198;
    private const double _trackOpacity = 0.15;

    private readonly Card _card = card;
    private readonly double _nameX = nameX;
    private readonly double _barX = barX;
    private readonly double _barWidth = _barEnd - barX;

    public IEnumerable<XElement> Draw(string title, Color color, IEnumerable<HorizontalBar> bars)
    {
        var rows = bars.AsReadOnly();
        var max = rows.Select(static bar => bar.Value).DefaultIfEmpty().Max();
        return _card.Draw(title, 23.5, color,
        [
            .. rows.SelectMany((bar, index) => DrawRow(bar, max, RowY(index))),
            .. rows.SelectMany((bar, index) => DrawPicture(bar, RowY(index))),
        ]);
    }

    private IEnumerable<XElement> DrawRow(HorizontalBar bar, double max, double y) =>
    [
        _card.DrawText(bar.Name, _nameX, y, 11, Palette.Text),
        _card.DrawBar(_barX, y - _barHeight, _barWidth, _barHeight, bar.Color, _trackOpacity),
        _card.DrawBar(_barX, y - _barHeight, bar.Value / max * _barWidth, _barHeight, bar.Color),
        _card.DrawTextAtRight(bar.Label, y, 11, Palette.Text),
    ];

    private IEnumerable<XElement> DrawPicture(HorizontalBar bar, double y) =>
        bar.Picture is { } picture ? [_card.DrawRoundPicture(picture, 10, y - 11, 14)] : [];

    private static double RowY(int index) => _firstRowY + (index * _rowHeight);
}
