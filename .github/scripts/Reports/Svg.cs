using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Creates elements of SVG images.</summary>
public static class Svg
{
    private static readonly XNamespace _namespace = "http://www.w3.org/2000/svg";

    /// <summary>Creates an image with a text alternative.</summary>
    public static XElement Create(Dimensions size, string title, params IEnumerable<object> content) =>
        Element("svg", [("xmlns", _namespace), .. size.ToAttributes(), ("role", "img"), ("aria-label", title)], [Title(title), .. content]);

    /// <summary>Creates a text alternative, which browsers show as a tooltip.</summary>
    public static XElement Title(string text) => Element("title", [], text);

    /// <summary>Creates a group that moves its content.</summary>
    public static XElement Group(Position offset, params IEnumerable<object> content) =>
        Element("g", [("transform", $"translate({offset.X} {offset.Y})")], content);

    public static XElement Text(string text, Position position) =>
        Element("text", position.ToAttributes(), text);

    public static XElement Rectangle(Position corner, Dimensions size, params IEnumerable<object> content) =>
        Element("rect", [.. corner.ToAttributes(), .. size.ToAttributes()], content);

    public static XElement Circle(Position center, double radius) =>
        Element("circle", [("cx", center.X), ("cy", center.Y), ("r", radius)]);

    public static XElement Line(Position start, Position end) =>
        Element("line", [("x1", start.X), ("y1", start.Y), ("x2", end.X), ("y2", end.Y)]);

    /// <summary>Creates a line through all points.</summary>
    public static XElement Polyline(IEnumerable<Position> points) =>
        Element("polyline", [("points", string.Join(' ', points.Select(static point => $"{point.X},{point.Y}")))]);

    /// <summary>Creates a picture from a link or a data URI.</summary>
    public static XElement Image(string source, Position corner, Dimensions size) =>
        Element("image", [.. corner.ToAttributes(), .. size.ToAttributes(), ("href", source)]);

    private static XElement Element(string name, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        new(_namespace + name, attributes.Select(static a => new XAttribute(a.Name, a.Value)), content);
}
