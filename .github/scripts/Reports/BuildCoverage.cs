using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>The code coverage of a build in percent.</summary>
public sealed record BuildCoverage(DateTimeOffset Time, double Lines, double Branches)
{
    /// <param name="report">The root element of a Cobertura report.</param>
    public static BuildCoverage Parse(XElement report) =>
        new(
            DateTimeOffset.FromUnixTimeSeconds((long)report.GetAttribute("timestamp")),
            ((double)report.GetAttribute("line-rate")).ToPercent(),
            ((double)report.GetAttribute("branch-rate")).ToPercent());
}

file static class Extensions
{
    extension(XElement element)
    {
        public XAttribute GetAttribute(string name) =>
            element.Attribute(name) ?? throw new InvalidDataException($"The element {element.Name} has no attribute {name}.");
    }
}
