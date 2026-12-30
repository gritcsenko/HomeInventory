using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the code coverage of builds as an SVG line chart, oldest first.</summary>
public sealed class CoverageHistory(IEnumerable<BuildCoverage> builds)
{
    /// <summary>The number of builds that fit on the activity panel.</summary>
    public const int Builds = 25;

    private readonly IReadOnlyCollection<BuildCoverage> _oldestFirst = builds.OrderBy(static build => build.Time).AsReadOnly();

    /// <summary>Draws the builds with equal steps between them.</summary>
    public XElement Draw()
    {
        const double step = 25;
        const int buildsPerLabel = 6;
        var latest = _oldestFirst.Count - 1;
        return new CoverageChart(
            [.. _oldestFirst.Select(static (build, index) => new CoveragePoint(index * step, build))],
            [.. _oldestFirst.Select((_, index) => new CoverageTick(index * step, FormatLabel(latest - index)))],
            latest * step).Draw();

        static string? FormatLabel(int buildsAgo) => buildsAgo switch
        {
            0 => "Latest",
            _ when buildsAgo % buildsPerLabel == 0 => $"{buildsAgo}",
            _ => null,
        };
    }
}
