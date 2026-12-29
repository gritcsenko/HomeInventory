using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Creates elements of SVG images.</summary>
public static class Svg
{
    private static readonly XNamespace _namespace = "http://www.w3.org/2000/svg";

    /// <summary>Creates an image with a text alternative.</summary>
    public static XElement Image(Dimensions size, string title, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        Element("svg", [("xmlns", _namespace), .. size.ToAttributes(), .. attributes, ("role", "img"), ("aria-label", title)], [Element("title", [], title), .. content]);

    public static XElement Element(string name, IEnumerable<(string Name, object Value)> attributes, params IEnumerable<object> content) =>
        new(_namespace + name, attributes.Select(static a => new XAttribute(a.Name, a.Value)), content);
}
