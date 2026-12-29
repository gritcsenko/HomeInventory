using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Creates elements of SVG images.</summary>
public static class Svg
{
    private static readonly XNamespace _namespace = "http://www.w3.org/2000/svg";

    /// <summary>Creates an image with a text alternative.</summary>
    public static XElement Image(double width, double height, string title, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        Element("svg", [("xmlns", _namespace), ("width", width), ("height", height), .. attributes, ("role", "img"), ("aria-label", title)], [Element("title", [], title), .. content]);

    public static XElement Element(string name, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        new(_namespace + name, attributes.Select(static a => new XAttribute(a.Name, a.Value)), content);
}
