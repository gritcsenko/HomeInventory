using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Creates elements of SVG images.</summary>
public static class Svg
{
    private static readonly XNamespace _namespace = "http://www.w3.org/2000/svg";

    /// <summary>Creates an image with a text alternative.</summary>
    public static XElement Image(Dimensions size, string title, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        Element("svg", [("xmlns", _namespace), .. size.ToAttributes(), .. attributes, ("role", "img"), ("aria-label", title)], [Title(title), .. content]);

    /// <summary>Creates a text alternative, which browsers show as a tooltip.</summary>
    public static XElement Title(string text) => Element("title", [], text);

    /// <summary>Creates a group that moves its content.</summary>
    public static XElement Group(Position offset, params IEnumerable<object> content) =>
        Element("g", [("transform", $"translate({offset.X} {offset.Y})")], content);

    public static XElement Text(string text, Position position, IEnumerable<(string Name, object Value)> attributes) =>
        Element("text", [.. position.ToAttributes(), .. attributes], text);

    public static XElement Rectangle(Position corner, Dimensions size, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        Element("rect", [.. corner.ToAttributes(), .. size.ToAttributes(), .. attributes], content);

    public static XElement Circle(Position center, double radius, IEnumerable<(string Name, object Value)> attributes) =>
        Element("circle", [("cx", center.X), ("cy", center.Y), ("r", radius), .. attributes]);

    public static XElement Line(Position start, Position end, IEnumerable<(string Name, object Value)> attributes) =>
        Element("line", [("x1", start.X), ("y1", start.Y), ("x2", end.X), ("y2", end.Y), .. attributes]);

    /// <summary>Creates a line through all points.</summary>
    public static XElement Polyline(IEnumerable<Position> points, IEnumerable<(string Name, object Value)> attributes) =>
        Element("polyline", [("points", string.Join(' ', points.Select(static point => $"{point.X},{point.Y}"))), .. attributes]);

    /// <summary>Creates a picture from a link or a data URI.</summary>
    public static XElement Picture(string source, Position corner, Dimensions size, IEnumerable<(string Name, object Value)> attributes) =>
        Element("image", [.. corner.ToAttributes(), .. size.ToAttributes(), .. attributes, ("href", source)]);

    private static XElement Element(string name, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        new(_namespace + name, attributes.Select(static a => new XAttribute(a.Name, a.Value)), content);
}
