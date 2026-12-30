using System.Xml.Linq;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class CoverageHistoryTests
{
    private static readonly DateTimeOffset _now = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void DrawByBuild_Should_ShowCoverageOfLatestBuildAsTextAlternative()
    {
        BuildCoverage[] builds = [new(_now, 89.9, 75, 85), new(_now.AddHours(-1), 80, 70, 75)];

        var actual = new CoverageHistory(builds).DrawByBuild().ToString();

        actual.Should()
            .StartWith("""<svg xmlns="http://www.w3.org/2000/svg" width="210" height="120" role="img" aria-label="Lines 89.9%, branches 75%, methods 85%" font-family="sans-serif" font-size="11">""")
            .And.Contain("<title>Lines 89.9%, branches 75%, methods 85%</title>");
    }

    [Fact]
    public void DrawByBuild_Should_DrawLinesScaledBetweenSurroundingTens()
    {
        BuildCoverage[] builds = [new(_now, 89.9, 75, 85), new(_now.AddHours(-1), 80, 70, 75)];

        var actual = new CoverageHistory(builds).DrawByBuild().ToString();

        actual.Should()
            .Contain("""<polyline points="84,50 104,10.4" fill="none" stroke="#2da44e" stroke-width="2" stroke-linejoin="round" />""")
            .And.Contain("""<circle cx="84" cy="50" r="4" fill="#2da44e" />""")
            .And.Contain("""<circle cx="104" cy="10.4" r="4" fill="#2da44e" />""")
            .And.Contain("""<polyline points="84,90 104,70" fill="none" stroke="#8250df" """)
            .And.Contain("""<polyline points="84,70 104,30" fill="none" stroke="#bf3989" """);
    }

    [Fact]
    public void DrawByBuild_Should_ShowTenPercentForSingleBuild()
    {
        var build = new BuildCoverage(_now, 100, 100, 100);

        var actual = new CoverageHistory([build]).DrawByBuild().ToString();

        actual.Should()
            .Contain("""<circle cx="84" cy="10" """)
            .And.Contain("""<line x1="84" y1="90" x2="84" y2="90" stroke="#8c959f" stroke-opacity="0.3" />""")
            .And.Contain("""<text x="32" y="94" fill="#6e7781" text-anchor="end" font-weight="400">90%</text>""")
            .And.Contain("""<text x="32" y="14" fill="#6e7781" text-anchor="end" font-weight="400">100%</text>""");
    }

    [Fact]
    public void DrawByBuild_Should_LabelStartAndEndOfLines()
    {
        BuildCoverage[] builds = [new(_now, 89.9, 75, 85), new(_now.AddHours(-1), 80, 70, 75)];

        var actual = new CoverageHistory(builds).DrawByBuild().ToString();

        actual.Should()
            .Contain("""<text x="76" y="54" fill="#6e7781" text-anchor="end" font-weight="600">80%</text>""")
            .And.Contain("""<text x="76" y="94" fill="#6e7781" text-anchor="end" font-weight="600">70%</text>""")
            .And.Contain("""<text x="112" y="14.4" fill="#6e7781" text-anchor="start" font-weight="600">Lines 89.9%</text>""")
            .And.Contain("""<text x="112" y="74" fill="#6e7781" text-anchor="start" font-weight="600">Branches 75%</text>""")
            .And.Contain("""<text x="76" y="74" fill="#6e7781" text-anchor="end" font-weight="600">75%</text>""")
            .And.Contain("""<text x="112" y="34" fill="#6e7781" text-anchor="start" font-weight="600">Methods 85%</text>""");
    }

    [Theory]
    [InlineData(81, 80, 90, 83.5, 96.5, 14)]
    [InlineData(80, 81, 90, 96.5, 83.5, 14)]
    [InlineData(91, 90, 92, 86, 99, 73)]
    [InlineData(90, 90, 90, 11, 24, 37)]
    [InlineData(80.1, 80, 80.2, 88, 101, 75)]
    public void DrawByBuild_Should_MoveLabelsOfCloseValuesApart(double lines, double branches, double methods, double linesY, double branchesY, double methodsY)
    {
        var build = new BuildCoverage(_now, lines, branches, methods);

        var actual = new CoverageHistory([build]).DrawByBuild().ToString();

        actual.Should()
            .Contain($"""y="{linesY}" fill="#6e7781" text-anchor="start" font-weight="600">Lines {lines}%<""")
            .And.Contain($"""y="{branchesY}" fill="#6e7781" text-anchor="start" font-weight="600">Branches {branches}%<""")
            .And.Contain($"""y="{methodsY}" fill="#6e7781" text-anchor="start" font-weight="600">Methods {methods}%<""");
    }

    [Fact]
    public void DrawByBuild_Should_CountEverySixthBuildBackFromLatest()
    {
        var builds = Enumerable.Range(0, 8).Select(static hour => new BuildCoverage(_now.AddHours(hour), 90, 80, 85));

        var actual = new CoverageHistory(builds).DrawByBuild();

        actual.Elements().Count(static e => e.Attribute("y2")?.Value == "94").Should().Be(8);
        actual.Elements().Where(static e => e.Attribute("y")?.Value == "114").Select(static e => e.ToString(SaveOptions.OmitDuplicateNamespaces)).Should().Equal(
            """<text x="104" y="114" fill="#6e7781" text-anchor="middle" font-weight="400" xmlns="http://www.w3.org/2000/svg">6</text>""",
            """<text x="224" y="114" fill="#6e7781" text-anchor="middle" font-weight="400" xmlns="http://www.w3.org/2000/svg">Latest</text>""",
            """<text x="62" y="114" fill="#6e7781" text-anchor="end" font-weight="400" xmlns="http://www.w3.org/2000/svg">Builds ago</text>""");
    }

    [Fact]
    public void DrawByDay_Should_NameTimeZone()
    {
        var build = new BuildCoverage(_now, 90, 80, 85);

        var actual = new CoverageHistory([build]).DrawByDay(_now).ToString();

        actual.Should().Contain("""<text x="32" y="114" fill="#6e7781" text-anchor="end" font-weight="400">UTC</text>""");
    }

    [Fact]
    public void DrawByDay_Should_ShowLastBuildOfEachOfLast30Days()
    {
        BuildCoverage[] builds =
        [
            new(_now.AddDays(-31), 50, 50, 50),
            new(_now.AddDays(-29).AddMinutes(-1), 80, 70, 75),
            new(_now.AddDays(-2).AddHours(-2), 10, 10, 10),
            new(_now.AddDays(-2).AddMinutes(-1), 80, 70, 75),
            new(_now.AddMinutes(-1), 90, 80, 85),
        ];

        var actual = new CoverageHistory(builds).DrawByDay(_now).ToString();

        actual.Should().Contain("""width="799" """).And.Contain("""651,50 672,50 693,10" """).And.Contain("""x2="693" y2="90" """);
    }

    [Fact]
    public void DrawByDay_Should_ShowDatesEverySevenDaysBeforeToday()
    {
        var build = new BuildCoverage(_now, 90, 80, 85);

        var actual = new CoverageHistory([build]).DrawByDay(_now);

        actual.Elements().Count(static e => e.Attribute("y2")?.Value == "94").Should().Be(30);
        actual.Elements().Where(static e => e.Attribute("text-anchor")?.Value == "middle").Select(static e => e.Value)
            .Should().Equal("Dec 1", "Dec 8", "Dec 15", "Dec 22", "Dec 29");
    }
}
