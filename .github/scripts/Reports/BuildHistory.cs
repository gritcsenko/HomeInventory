using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws workflow runs as an SVG bar chart, oldest first.</summary>
public static class BuildHistory
{
    private const int ChartHeight = 40;

    public static XElement Draw(IReadOnlyCollection<WorkflowRun> latestFirst)
    {
        var average = TimeSpan.FromSeconds(Math.Round(latestFirst.Average(static run => run.Duration.TotalSeconds), MidpointRounding.AwayFromZero));
        var summary = $"{latestFirst.Count(static run => run.Conclusion == "success")} of {latestFirst.Count} passed, average {Format(average)}";
        var longest = latestFirst.Max(static run => run.Duration);
        return Svg.Image(250, ChartHeight + 20, summary, [],
            latestFirst.Reverse().Select((run, index) => DrawBar(run, index * 10, run.Duration / longest * ChartHeight)),
            Svg.Element("text", [("x", 0), ("y", ChartHeight + 15), ("font-family", "sans-serif"), ("font-size", 11), ("fill", Palette.Text)], summary));
    }

    private static XElement DrawBar(WorkflowRun run, int x, double height) =>
        Svg.Element("rect", [("x", x), ("y", ChartHeight - height), ("width", 8), ("height", height), ("fill", Color(run.Conclusion))],
            Svg.Element("title", [], $"#{run.RunNumber}: {run.Conclusion}, {Format(run.Duration)}"));

    private static string Color(string conclusion) =>
        conclusion switch
        {
            "success" => Palette.Green,
            "failure" or "timed_out" or "startup_failure" => Palette.Red,
            _ => Palette.Gray,
        };

    private static string Format(TimeSpan duration) => $"{(int)duration.TotalMinutes}m {duration.Seconds}s";
}
