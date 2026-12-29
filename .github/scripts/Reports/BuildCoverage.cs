using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>The code coverage of a build in percent.</summary>
public sealed record BuildCoverage(DateTimeOffset Time, double Lines, double Branches)
{
    /// <param name="report">The root element of a Cobertura report.</param>
    public static BuildCoverage Parse(XElement report) =>
        new(
            DateTimeOffset.FromUnixTimeSeconds((long)report.Attribute("timestamp")!),
            ((double)report.Attribute("line-rate")!).ToPercent(),
            ((double)report.Attribute("branch-rate")!).ToPercent());
}
