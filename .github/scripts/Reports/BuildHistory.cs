using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws workflow runs as an SVG bar chart, oldest first.</summary>
public sealed class BuildHistory(IReadOnlyCollection<WorkflowRun> latestFirst)
{
    private const double _chartHeight = 40;
    private const double _runWidth = 10;
    private const double _summaryWidth = 250;

    private readonly IReadOnlyCollection<WorkflowRun> _latestFirst = latestFirst;
    private readonly TimeSpan _longest = latestFirst.Max(static run => run.Duration);

    public XElement Draw()
    {
        var average = TimeSpan.FromSeconds(Math.Round(_latestFirst.Average(static run => run.Duration.TotalSeconds), MidpointRounding.AwayFromZero));
        var summary = $"{_latestFirst.Count(static run => run.Conclusion == "success")} of {_latestFirst.Count} passed, average {average.Format()}";
        return Svg.Image(new(Math.Max(_latestFirst.Count * _runWidth, _summaryWidth), _chartHeight + 20), summary, [],
            _latestFirst.Reverse().Select(DrawBar),
            Svg.Element("text", [.. new Position(0, _chartHeight + 15).ToAttributes(), ("font-family", "sans-serif"), ("font-size", 11), ("fill", Palette.Text)], summary));
    }

    private XElement DrawBar(WorkflowRun run, int index)
    {
        var height = run.Duration / _longest * _chartHeight;
        return Svg.Element("rect", [.. new Position(index * _runWidth, _chartHeight - height).ToAttributes(), .. new Dimensions(_runWidth - 2, height).ToAttributes(), ("fill", ChooseColor(run.Conclusion))],
            Svg.Element("title", [], $"#{run.RunNumber}: {run.Conclusion}, {run.Duration.Format()}"));
    }

    private static Color ChooseColor(string conclusion) =>
        conclusion switch
        {
            "success" => Palette.Green,
            "failure" or "timed_out" or "startup_failure" => Palette.Red,
            _ => Palette.Gray,
        };
}

file static class Extensions
{
    extension(TimeSpan duration)
    {
        public string Format() => $"{(int)duration.TotalMinutes}m {duration.Seconds}s";
    }
}
