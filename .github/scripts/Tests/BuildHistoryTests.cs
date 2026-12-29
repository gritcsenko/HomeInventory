using System.Xml.Linq;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class BuildHistoryTests
{
    private static readonly DateTimeOffset _start = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Draw_Should_SummarizeRuns()
    {
        WorkflowRun[] latestFirst = [Run(2, "failure", 60), Run(1, "success", 121)];

        var actual = new BuildHistory(latestFirst).Draw().ToString();

        actual.Should()
            .StartWith("""<svg xmlns="http://www.w3.org/2000/svg" width="250" height="60" role="img" aria-label="1 of 2 passed, average 1m 31s">""")
            .And.Contain("<title>1 of 2 passed, average 1m 31s</title>")
            .And.Contain("""<text x="0" y="55" font-family="sans-serif" font-size="11" fill="#6e7781">1 of 2 passed, average 1m 31s</text>""");
    }

    [Fact]
    public void Draw_Should_FitAllRuns()
    {
        var runs = Enumerable.Repeat(Run(1, "success", 60), 26).AsReadOnly();

        var actual = new BuildHistory(runs).Draw();

        actual.Should().HaveAttributeWithValue("width", "260");
    }

    [Fact]
    public void Draw_Should_ShowOldestRunFirstWithHeightByDuration()
    {
        WorkflowRun[] latestFirst = [Run(2, "success", 30), Run(1, "success", 120)];

        var actual = new BuildHistory(latestFirst).Draw().ToString(SaveOptions.DisableFormatting);

        actual.Should().Contain(
            """<rect x="0" y="0" width="8" height="40" fill="#2da44e"><title>#1: success, 2m 0s</title></rect>"""
            + """<rect x="10" y="30" width="8" height="10" fill="#2da44e"><title>#2: success, 0m 30s</title></rect>""");
    }

    [Theory]
    [InlineData("failure", "#cf222e")]
    [InlineData("timed_out", "#cf222e")]
    [InlineData("startup_failure", "#cf222e")]
    [InlineData("cancelled", "#8c959f")]
    public void Draw_Should_ShowConclusionAsColor(string conclusion, string color)
    {
        var run = Run(1, conclusion, 60);

        var actual = new BuildHistory([run]).Draw().ToString();

        actual.Should().Contain($"fill=\"{color}\"");
    }

    private static WorkflowRun Run(int number, string conclusion, int seconds) =>
        new(number, conclusion, _start, _start.AddSeconds(seconds));
}
