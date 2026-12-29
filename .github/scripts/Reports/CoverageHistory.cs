using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the code coverage of builds as an SVG line chart, oldest first.</summary>
public sealed class CoverageHistory(IEnumerable<BuildCoverage> builds)
{
    private readonly IReadOnlyCollection<BuildCoverage> _oldestFirst = builds.OrderBy(static build => build.Time).AsReadOnly();

    /// <summary>Draws up to 25 builds with equal steps between them.</summary>
    public XElement DrawByBuild()
    {
        const double step = 20;
        const int lastBuild = 24;
        const int buildsPerLabel = 6;
        return new CoverageChart(
            [.. _oldestFirst.Select(static (build, index) => new CoveragePoint(index * step, build))],
            [.. _oldestFirst.Select(static (build, index) => new CoverageTick(index * step, index % buildsPerLabel == 0 ? $"{build.Time:MMM d, HH:mm}" : null))],
            lastBuild * step).Draw();
    }

    /// <summary>Draws the last 30 days. A day without a build has the coverage of the last build before it.</summary>
    public XElement DrawByDay(DateTimeOffset now)
    {
        const double step = 21;
        const int lastDay = MonthlyActivity.Days - 1;
        const int daysPerLabel = 7;
        var days = Enumerable.Range(0, lastDay + 1).AsReadOnly();
        return new CoverageChart(
            [
                .. from day in days
                   from build in _oldestFirst.Where(build => lastDay - Math.Floor((now - build.Time).TotalDays) <= day).TakeLast(1)
                   select new CoveragePoint(day * step, build),
            ],
            [.. days.Select(day => new CoverageTick(day * step, (lastDay - day) % daysPerLabel == 0 ? $"{now.AddDays(day - lastDay):MMM d}" : null))],
            lastDay * step).Draw();
    }
}
