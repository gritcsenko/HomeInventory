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
        Svg.Rectangle(_corner, _size, [("rx", 5), ("fill", "none"), ("stroke", Palette.Gray), ("stroke-opacity", 0.5)]),
        DrawText(title, titlePosition, 14, color),
        .. content,
    ];

    public XElement DrawText(string text, Position position, int size, Color color) => DrawText(text, position, size, color, "start");

    /// <summary>Draws a text that ends at a position. The position starts at the top right corner of the card and grows to the left.</summary>
    public XElement DrawTextAtRight(string text, Position position, int size, Color color) => DrawText(text, position with { X = _size.Width - position.X }, size, color, "end");

    public XElement DrawRoundPicture(string picture, Position position, int size) =>
        Svg.Picture(picture, Place(position), new(size, size), [("style", "clip-path: circle(50%)")]);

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
        Svg.Rectangle(Place(position), barSize, [("rx", 1), ("fill", color), ("fill-opacity", opacity)]);

    public XElement DrawImage(XElement image, Position position) => Svg.Group(Place(position), image);

    private XElement DrawText(string text, Position position, int size, Color color, string anchor) =>
        Svg.Text(text, Place(position), [("font-size", size), ("fill", color), ("text-anchor", anchor)]);

    private Position Place(Position position) => new(_corner.X + position.X, _corner.Y + position.Y);
}
