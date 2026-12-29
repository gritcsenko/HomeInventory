using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A box of the activity panel. The positions of its content start at its top left corner.</summary>
public sealed class Card(Position corner, Dimensions size)
{
    private readonly Position _corner = corner;
    private readonly Dimensions _size = size;

    public double Width => _size.Width;

    /// <summary>Draws the border and the title of the card, and then its content.</summary>
    public IEnumerable<XElement> Draw(string title, Position titlePosition, Color color, params IEnumerable<XElement> content) =>
    [
        Svg.Element("rect", [.. _corner.ToAttributes(), .. _size.ToAttributes(), ("rx", 5), ("fill", "none"), ("stroke", Palette.Gray), ("stroke-opacity", 0.5)]),
        DrawText(title, titlePosition, 14, color),
        .. content,
    ];

    public XElement DrawText(string text, Position position, int size, Color color) => DrawText(text, position, size, color, "start");

    /// <summary>Draws a text that ends at a position. The position starts at the top right corner of the card and grows to the left.</summary>
    public XElement DrawTextAtRight(string text, Position position, int size, Color color) => DrawText(text, position with { X = _size.Width - position.X }, size, color, "end");

    public XElement DrawRoundPicture(string picture, Position position, int size) =>
        Svg.Element("image", [.. Place(position).ToAttributes(), .. new Dimensions(size, size).ToAttributes(), ("style", "clip-path: circle(50%)"), ("href", picture)]);

    /// <summary>Draws a square for each number. The largest number has the strongest color.</summary>
    public IEnumerable<XElement> DrawHeatmap(IEnumerable<int> numbers, Position position, int step, Color color)
    {
        const int gap = 1;
        const double zeroOpacity = 0.15;
        const double lowestOpacity = 0.35;
        var squares = numbers.AsReadOnly();
        var max = squares.Max();
        var square = new Dimensions(step - gap, step - gap);
        return squares.Select((number, index) => DrawBar(position with { X = position.X + (index * step) }, square, color, number == 0 ? zeroOpacity : lowestOpacity + ((1 - lowestOpacity) * number / max)));
    }

    public XElement DrawBar(Position position, Dimensions barSize, Color color, double opacity = 1) =>
        Svg.Element("rect", [.. Place(position).ToAttributes(), .. barSize.ToAttributes(), ("rx", 1), ("fill", color), ("fill-opacity", opacity)]);

    public XElement DrawImage(XElement image, Position position)
    {
        var (x, y) = Place(position);
        return Svg.Element("g", [("transform", $"translate({x} {y})")], image);
    }

    private XElement DrawText(string text, Position position, int size, Color color, string anchor) =>
        Svg.Element("text", [.. Place(position).ToAttributes(), ("font-size", size), ("fill", color), ("text-anchor", anchor)], text);

    private Position Place(Position position) => new(_corner.X + position.X, _corner.Y + position.Y);
}
