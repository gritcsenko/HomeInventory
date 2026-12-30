using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the code coverage of builds as an SVG line chart, oldest first.</summary>
public sealed class CoverageHistory(IEnumerable<BuildCoverage> builds)
{
    private readonly IReadOnlyCollection<BuildCoverage> _oldestFirst = builds.OrderBy(static build => build.Time).AsReadOnly();

    /// <summary>Draws the builds with equal steps between them.</summary>
    public XElement DrawByBuild()
    {
        const double step = 20;
        const int buildsPerLabel = 6;
        var latest = _oldestFirst.Count - 1;
        return new CoverageChart(
            [.. _oldestFirst.Select(static (build, index) => new CoveragePoint(index * step, build))],
            [.. _oldestFirst.Select((_, index) => new CoverageTick(index * step, FormatLabel(latest - index)))],
            latest * step,
            new("Builds ago", 62)).Draw();

        static string? FormatLabel(int buildsAgo) => buildsAgo switch
        {
            0 => "Latest",
            _ when buildsAgo % buildsPerLabel == 0 => $"{buildsAgo}",
            _ => null,
        };
    }

    /// <summary>Draws the last 30 days for the activity panel. A day without a build has the coverage of the last build before it.</summary>
    public XElement DrawByDay(DateTimeOffset now)
    {
        const int lastDay = MonthlyActivity.Days - 1;
        const double step = (ActivityPanel.CoverageChartWidth - CoverageChart.LabelsWidth) / lastDay;
        const int daysPerLabel = 7;
        var days = Enumerable.Range(0, lastDay + 1).AsReadOnly();
        return new CoverageChart(
            [
                .. from day in days
                   from build in _oldestFirst.Where(build => lastDay - Math.Floor((now - build.Time).TotalDays) <= day).TakeLast(1)
                   select new CoveragePoint(day * step, build),
            ],
            [.. days.Select(day => new CoverageTick(day * step, (lastDay - day) % daysPerLabel == 0 ? $"{now.AddDays(day - lastDay):MMM d}" : null))],
            lastDay * step,
            new("UTC", 32)).Draw();
    }
}
