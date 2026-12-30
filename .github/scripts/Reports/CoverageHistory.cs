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

    /// <summary>Draws the last 3 months for the activity panel. A day without a build has the coverage of the last build before it.</summary>
    public XElement DrawByDay(DateTimeOffset now)
    {
        const double width = ActivityPanel.CoverageChartWidth - CoverageChart.LabelsWidth;
        const int daysPerLabel = 14;
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var lastDay = today.DayNumber - ContributionCalendar.GetFirstDay(today).DayNumber;
        var days = Enumerable.Range(0, lastDay + 1).AsReadOnly();
        return new CoverageChart(
            [
                .. from day in days
                   from build in _oldestFirst.Where(build => lastDay - Math.Floor((now - build.Time).TotalDays) <= day).TakeLast(1)
                   select new CoveragePoint(GetX(day), build),
            ],
            [.. days.Select(day => new CoverageTick(GetX(day), (lastDay - day) % daysPerLabel == 0 ? $"{today.AddDays(day - lastDay):MMM d}" : null))],
            width,
            new("UTC", 32)).Draw();

        double GetX(int day) => (width * day / lastDay).RoundTo(10);
    }
}
