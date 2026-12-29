using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A box of the activity panel. The positions of its content start at its top left corner.</summary>
public sealed class Card(double left, double top, double width, double height, double titleX = 10)
{
    private readonly double _left = left;
    private readonly double _top = top;
    private readonly double _width = width;
    private readonly double _height = height;
    private readonly double _titleX = titleX;

    /// <summary>Draws the border and the title of the card, and then its content.</summary>
    public IEnumerable<XElement> Draw(string title, double titleY, Color color, params IEnumerable<XElement> content) =>
    [
        Svg.Element("rect", [("x", _left), ("y", _top), ("width", _width), ("height", _height), ("rx", 5), ("fill", "none"), ("stroke", Palette.Gray), ("stroke-opacity", 0.5)]),
        DrawText(title, _titleX, titleY, 14, color),
        .. content,
    ];

    public XElement DrawText(string text, double x, double y, int size, Color color) => DrawText(text, x, y, size, color, "start");

    /// <summary>Draws a text that ends on the right side of the card.</summary>
    public XElement DrawTextAtRight(string text, double y, int size, Color color) => DrawText(text, _width - 10, y, size, color, "end");

    public XElement DrawRoundPicture(string picture, double x, double y, int size) =>
        Svg.Element("image", [("x", _left + x), ("y", _top + y), ("width", size), ("height", size), ("style", "clip-path: circle(50%)"), ("href", picture)]);

    /// <summary>Draws a square for each number. The largest number has the strongest color.</summary>
    public IEnumerable<XElement> DrawHeatmap(IEnumerable<int> numbers, double x, double y, int step, Color color)
    {
        const int gap = 1;
        const double zeroOpacity = 0.15;
        const double lowestOpacity = 0.35;
        var squares = numbers.AsReadOnly();
        var max = squares.Max();
        return squares.Select((number, index) => DrawBar(x + (index * step), y, step - gap, step - gap, color, number == 0 ? zeroOpacity : lowestOpacity + ((1 - lowestOpacity) * number / max)));
    }

    public XElement DrawBar(double x, double y, double barWidth, double barHeight, Color color, double opacity = 1) =>
        Svg.Element("rect", [("x", _left + x), ("y", _top + y), ("width", barWidth), ("height", barHeight), ("rx", 1), ("fill", color), ("fill-opacity", opacity)]);

    public XElement DrawImage(XElement image, double x, double y) =>
        Svg.Element("g", [("transform", $"translate({_left + x} {_top + y})")], image);

    private XElement DrawText(string text, double x, double y, int size, Color color, string anchor) =>
        Svg.Element("text", [("x", _left + x), ("y", _top + y), ("font-size", size), ("fill", color), ("text-anchor", anchor)], text);
}
