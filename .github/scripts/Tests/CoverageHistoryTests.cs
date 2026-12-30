using System.Xml.Linq;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class CoverageHistoryTests
{
    private static readonly DateTimeOffset _now = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Draw_Should_ShowCoverageOfLatestBuildAsTextAlternative()
    {
        BuildCoverage[] builds = [new(_now, 89.9, 75, 85), new(_now.AddHours(-1), 80, 70, 75)];

        var actual = new CoverageHistory(builds).Draw().ToString();

        actual.Should()
            .StartWith("""<svg xmlns="http://www.w3.org/2000/svg" width="215" height="120" role="img" aria-label="Lines 89.9%, branches 75%, methods 85%" font-family="sans-serif" font-size="11">""")
            .And.Contain("<title>Lines 89.9%, branches 75%, methods 85%</title>");
    }

    [Fact]
    public void Draw_Should_DrawLinesScaledBetweenSurroundingTens()
    {
        BuildCoverage[] builds = [new(_now, 89.9, 75, 85), new(_now.AddHours(-1), 80, 70, 75)];

        var actual = new CoverageHistory(builds).Draw().ToString();

        actual.Should()
            .Contain("""<polyline points="84,50 109,10.4" fill="none" stroke="#2da44e" stroke-width="2" stroke-linejoin="round" />""")
            .And.Contain("""<circle cx="84" cy="50" r="4" fill="#2da44e" />""")
            .And.Contain("""<circle cx="109" cy="10.4" r="4" fill="#2da44e" />""")
            .And.Contain("""<polyline points="84,90 109,70" fill="none" stroke="#8250df" """)
            .And.Contain("""<polyline points="84,70 109,30" fill="none" stroke="#bf3989" """);
    }

    [Fact]
    public void Draw_Should_ShowTenPercentForSingleBuild()
    {
        var build = new BuildCoverage(_now, 100, 100, 100);

        var actual = new CoverageHistory([build]).Draw().ToString();

        actual.Should()
            .Contain("""<circle cx="84" cy="10" """)
            .And.Contain("""<line x1="84" y1="90" x2="84" y2="90" stroke="#8c959f" stroke-opacity="0.3" />""")
            .And.Contain("""<text x="32" y="94" fill="#6e7781" text-anchor="end" font-weight="400">90%</text>""")
            .And.Contain("""<text x="32" y="14" fill="#6e7781" text-anchor="end" font-weight="400">100%</text>""");
    }

    [Fact]
    public void Draw_Should_LabelStartAndEndOfLines()
    {
        BuildCoverage[] builds = [new(_now, 89.9, 75, 85), new(_now.AddHours(-1), 80, 70, 75)];

        var actual = new CoverageHistory(builds).Draw().ToString();

        actual.Should()
            .Contain("""<text x="76" y="54" fill="#6e7781" text-anchor="end" font-weight="600">80%</text>""")
            .And.Contain("""<text x="76" y="94" fill="#6e7781" text-anchor="end" font-weight="600">70%</text>""")
            .And.Contain("""<text x="117" y="14.4" fill="#6e7781" text-anchor="start" font-weight="600">Lines 89.9%</text>""")
            .And.Contain("""<text x="117" y="74" fill="#6e7781" text-anchor="start" font-weight="600">Branches 75%</text>""")
            .And.Contain("""<text x="76" y="74" fill="#6e7781" text-anchor="end" font-weight="600">75%</text>""")
            .And.Contain("""<text x="117" y="34" fill="#6e7781" text-anchor="start" font-weight="600">Methods 85%</text>""");
    }

    [Theory]
    [InlineData(81, 80, 90, 83.5, 96.5, 14)]
    [InlineData(80, 81, 90, 96.5, 83.5, 14)]
    [InlineData(91, 90, 92, 86, 99, 73)]
    [InlineData(90, 90, 90, 11, 24, 37)]
    [InlineData(80.1, 80, 80.2, 88, 101, 75)]
    public void Draw_Should_MoveLabelsOfCloseValuesApart(double lines, double branches, double methods, double linesY, double branchesY, double methodsY)
    {
        var build = new BuildCoverage(_now, lines, branches, methods);

        var actual = new CoverageHistory([build]).Draw().ToString();

        actual.Should()
            .Contain($"""y="{linesY}" fill="#6e7781" text-anchor="start" font-weight="600">Lines {lines}%<""")
            .And.Contain($"""y="{branchesY}" fill="#6e7781" text-anchor="start" font-weight="600">Branches {branches}%<""")
            .And.Contain($"""y="{methodsY}" fill="#6e7781" text-anchor="start" font-weight="600">Methods {methods}%<""");
    }

    [Fact]
    public void Draw_Should_CountEverySixthBuildBackFromLatest()
    {
        var builds = Enumerable.Range(0, 8).Select(static hour => new BuildCoverage(_now.AddHours(hour), 90, 80, 85));

        var actual = new CoverageHistory(builds).Draw();

        actual.Elements().Count(static e => e.Attribute("y2")?.Value == "94").Should().Be(8);
        actual.Elements().Where(static e => e.Attribute("text-anchor")?.Value == "middle").Select(static e => (e.Attribute("x")?.Value, e.Value))
            .Should().Equal(("109", "6"), ("259", "Latest"));
    }

    [Fact]
    public void Draw_Should_NameHorizontalAxis()
    {
        var build = new BuildCoverage(_now, 90, 80, 85);

        var actual = new CoverageHistory([build]).Draw().ToString();

        actual.Should().Contain("""<text x="7" y="114" fill="#6e7781" text-anchor="start" font-weight="400">Builds ago</text>""");
    }
}
