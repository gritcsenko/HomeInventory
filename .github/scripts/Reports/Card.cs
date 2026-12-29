using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A box of the activity panel. The positions of its content start at its top left corner.</summary>
public sealed class Card(double left, double top, int width, int height, double titleX = 10)
{
    /// <summary>Draws the border and the title of the card, and then its content.</summary>
    public IEnumerable<XElement> Draw(string title, double titleY, string color, params IEnumerable<XElement> content) =>
    [
        Svg.Element("rect", [("x", left), ("y", top), ("width", width), ("height", height), ("rx", 5), ("fill", "none"), ("stroke", Palette.Gray), ("stroke-opacity", 0.5)]),
        DrawText(title, titleX, titleY, 14, color),
        .. content,
    ];

    public XElement DrawText(string text, double x, double y, int size, string color) => DrawText(text, x, y, size, color, "start");

    /// <summary>Draws a text that ends at the right side of the card.</summary>
    public XElement DrawTextAtRight(string text, double y, int size, string color) => DrawText(text, width - 10, y, size, color, "end");

    public XElement DrawBar(double x, double y, double barWidth, double barHeight, string color, double opacity = 1) =>
        Svg.Element("rect", [("x", left + x), ("y", top + y), ("width", barWidth), ("height", barHeight), ("rx", 1), ("fill", color), ("fill-opacity", opacity)]);

    public XElement DrawRoundPicture(string picture, double x, double y, int size) =>
        Svg.Element("image", [("x", left + x), ("y", top + y), ("width", size), ("height", size), ("style", "clip-path: circle(50%)"), ("href", picture)]);

    /// <summary>Draws a square for each number. The largest number has the strongest color.</summary>
    public IEnumerable<XElement> DrawHeatmap(IEnumerable<int> numbers, double x, double y, int step, string color)
    {
        const int gap = 1;
        const double zeroOpacity = 0.15;
        const double lowestOpacity = 0.35;
        var squares = numbers.AsReadOnly();
        var max = squares.Max();
        return squares.Select((number, index) => DrawBar(x + (index * step), y, step - gap, step - gap, color, number == 0 ? zeroOpacity : lowestOpacity + ((1 - lowestOpacity) * number / max)));
    }

    public XElement DrawImage(XElement image, double x, double y) =>
        Svg.Element("g", [("transform", $"translate({left + x} {top + y})")], image);

    private XElement DrawText(string text, double x, double y, int size, string color, string anchor) =>
        Svg.Element("text", [("x", left + x), ("y", top + y), ("font-size", size), ("fill", color), ("text-anchor", anchor)], text);
}
