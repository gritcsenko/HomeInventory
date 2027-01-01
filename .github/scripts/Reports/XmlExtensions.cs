using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

public static class XmlExtensions
{
    public static XAttribute GetAttribute(this XElement element, string name) =>
        element.Attribute(name) ?? throw new InvalidDataException($"The element {element.Name} has no attribute {name}.");
}
