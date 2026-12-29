using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws a row with a name, a bar and a label for each value on a card.</summary>
public sealed class BarsCard(Card card, double nameX = BarsCard._contentLeft, double barX = 74)
{
    public const double HeaderHeight = 42;
    public const double RowHeight = 17;
    public const double NameBesidePictureX = _contentLeft + _pictureSize + 4;

    private const double _contentLeft = 10;
    private const double _firstRowY = HeaderHeight + 1.5;
    private const double _barHeight = 8;
    private const double _labelWidth = 68;
    private const int _pictureSize = 14;
    private const double _trackOpacity = 0.15;

    private readonly Card _card = card;
    private readonly double _nameX = nameX;
    private readonly double _barX = barX;
    private readonly double _barWidth = card.Width - _labelWidth - barX;

    public IEnumerable<XElement> Draw(string title, Color color, IEnumerable<HorizontalBar> bars)
    {
        var rows = bars.AsReadOnly();
        var max = rows.Select(static bar => bar.Value).DefaultIfEmpty().Max();
        return _card.Draw(title, new(_contentLeft, 23.5), color,
        [
            .. rows.SelectMany((bar, index) => DrawRow(bar, max, RowY(index))),
            .. rows.SelectMany((bar, index) => DrawPicture(bar, RowY(index))),
        ]);
    }

    private IEnumerable<XElement> DrawRow(HorizontalBar bar, double max, double y)
    {
        var barPosition = new Position(_barX, y - _barHeight);
        var track = new Dimensions(_barWidth, _barHeight);
        return
        [
            _card.DrawText(bar.Name, new(_nameX, y), 11, Palette.Text),
            _card.DrawBar(barPosition, track, bar.Color, _trackOpacity),
            _card.DrawBar(barPosition, track with { Width = bar.Value / max * _barWidth }, bar.Color),
            _card.DrawTextAtRight(bar.Label, new(10, y), 11, Palette.Text),
        ];
    }

    private IEnumerable<XElement> DrawPicture(HorizontalBar bar, double y) =>
        bar.Picture is { } picture ? [_card.DrawRoundPicture(picture, new(_contentLeft, y - 11), _pictureSize)] : [];

    private static double RowY(int index) => _firstRowY + (index * RowHeight);
}
