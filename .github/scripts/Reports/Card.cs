using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A box of the activity panel. The positions of its content start at its top left corner.</summary>
public sealed class Card(double left, double top, int width, int height, double titleX = 10)
{
    public XElement DrawBorder() =>
        Svg.Element("rect", [("x", left), ("y", top), ("width", width), ("height", height), ("rx", 5), ("fill", "none"), ("stroke", Palette.Gray), ("stroke-opacity", 0.5)]);

    public XElement DrawTitle(string text, double y, string color) => DrawText(text, titleX, y, 14, color);

    public XElement DrawText(string text, double x, double y, int size, string color) => DrawText(text, x, y, size, color, "start");

    /// <summary>Draws a text that ends at the right side of the card.</summary>
    public XElement DrawTextAtRight(string text, double y, int size, string color) => DrawText(text, width - 10, y, size, color, "end");

    private XElement DrawBar(double x, double y, double barWidth, double barHeight, string color, double opacity = 1) =>
        Svg.Element("rect", [("x", left + x), ("y", top + y), ("width", barWidth), ("height", barHeight), ("rx", 1), ("fill", color), ("fill-opacity", opacity)]);

    private XElement DrawRoundPicture(string picture, double x, double y, int size) =>
        Svg.Element("image", [("x", left + x), ("y", top + y), ("width", size), ("height", size), ("style", "clip-path: circle(50%)"), ("href", picture)]);

    /// <summary>Draws a square for each number. The largest number has the strongest color.</summary>
    public IEnumerable<XElement> DrawHeatmap(IEnumerable<int> numbers, double x, double y, int step, string color)
    {
        IReadOnlyCollection<int> squares = [.. numbers];
        var max = squares.Max();
        return squares.Select((number, index) => DrawBar(x + (index * step), y, step - 1, step - 1, color, number == 0 ? 0.15 : 0.35 + (0.65 * number / max)));
    }

    public IEnumerable<XElement> DrawLegend(string title, string color, params IEnumerable<(string Name, string Color)> legend) =>
    [
        DrawBorder(),
        DrawTitle(title, 24, color),
        .. legend.Select((item, index) => DrawTextAtRight($"● {item.Name}", 16 + (index * 14), 11, item.Color)),
    ];

    /// <summary>Draws a bar for each day, with bots stacked on top of people.</summary>
    public IEnumerable<XElement> DrawDays(MonthlyActivity activity, int x, int barWidth, int max, string color)
    {
        const int bottom = 119;
        const int maxHeight = 72;
        const int step = 8;
        foreach (var (day, (peopleCount, botsCount)) in activity.People.Zip(activity.Bots).Index())
        {
            var barX = x + (day * step);
            var people = (double)peopleCount / max * maxHeight;
            var bots = (double)botsCount / max * maxHeight;
            if (people > 0)
            {
                yield return DrawBar(barX, bottom - people, barWidth, people, color);
            }

            if (bots > 0)
            {
                yield return DrawBar(barX, bottom - people - bots, barWidth, bots, Palette.Gray);
            }
        }
    }

    /// <summary>Draws a row with a name, a bar and a label for each value.</summary>
    public IEnumerable<XElement> DrawBars(string title, string color, IEnumerable<HorizontalBar> bars, int nameX = 10, int barX = 74)
    {
        var barWidth = 198 - barX;
        IReadOnlyCollection<HorizontalBar> rows = [.. bars];
        var max = rows.Select(static bar => bar.Value).DefaultIfEmpty().Max();
        return
        [
            DrawBorder(),
            DrawTitle(title, 23.5, color),
            .. rows.SelectMany((bar, index) => DrawRow(bar, RowY(index))),
            .. rows.SelectMany((bar, index) => DrawPicture(bar, RowY(index))),
        ];

        IEnumerable<XElement> DrawRow(HorizontalBar bar, double y) =>
        [
            DrawText(bar.Name, nameX, y, 11, Palette.Text),
            DrawBar(barX, y - 8, barWidth, 8, bar.Color, 0.15),
            DrawBar(barX, y - 8, bar.Value / max * barWidth, 8, bar.Color),
            DrawTextAtRight(bar.Label, y, 11, Palette.Text),
        ];

        IEnumerable<XElement> DrawPicture(HorizontalBar bar, double y) =>
            bar.Picture is { } picture ? [DrawRoundPicture(picture, 10, y - 11, 14)] : [];
    }

    public XElement DrawImage(XElement image, double x, double y) =>
        Svg.Element("g", [("transform", $"translate({left + x} {top + y})")], image);

    private XElement DrawText(string text, double x, double y, int size, string color, string anchor) =>
        Svg.Element("text", [("x", left + x), ("y", top + y), ("font-size", size), ("fill", color), ("text-anchor", anchor)], text);

    private static double RowY(int index) => 43.5 + (index * 17);
}
