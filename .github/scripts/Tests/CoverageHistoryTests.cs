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
            .StartWith("""<svg xmlns="http://www.w3.org/2000/svg" width="250" height="120" role="img" aria-label="Lines 89.9%, branches 75%, methods 85%" font-family="sans-serif" font-size="11">""")
            .And.Contain("<title>Lines 89.9%, branches 75%, methods 85%</title>");
    }

    [Fact]
    public void DrawByBuild_Should_DrawLinesOnLogScaleDownFromHighestCoverage()
    {
        BuildCoverage[] builds = [new(_now, 85, 78, 84), new(_now.AddHours(-1), 82, 70, 78)];

        var actual = new CoverageHistory(builds).DrawByBuild().ToString();

        actual.Should()
            .Contain("""<polyline points="84,50 104,10" fill="none" stroke="#2da44e" stroke-width="2" stroke-linejoin="round" />""")
            .And.Contain("""<circle cx="84" cy="50" r="4" fill="#2da44e" />""")
            .And.Contain("""<circle cx="104" cy="10" r="4" fill="#2da44e" />""")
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
            .And.Contain("""<text x="99" y="94" fill="#6e7781" text-anchor="start" font-weight="400">90%</text>""")
            .And.Contain("""<text x="99" y="14" fill="#6e7781" text-anchor="start" font-weight="400">100%</text>""");
    }

    [Theory]
    [InlineData(93, 70, "93%", "92%", "90%", "85%", "80%", "70%")]
    [InlineData(93, 81.1, "93%", "92%", "90%", "88%", "85%", "80%")]
    [InlineData(93.4, 81.1, "93.4%", "92%", "90%", "88%", "85%", "80%")]
    public void DrawByBuild_Should_MarkHighestCoverageAndRoundPercentsThatFitBelowIt(double highest, double lowest, params string[] expected)
    {
        BuildCoverage[] builds = [new(_now, highest, lowest, highest), new(_now.AddHours(-1), highest, lowest, highest)];

        var actual = new CoverageHistory(builds).DrawByBuild();

        actual.Elements().Where(static e => e.Attribute("x")?.Value == "119").Select(static e => e.Value).Should().Equal(expected);
    }

    [Fact]
    public void DrawByBuild_Should_DrawAxisAtRight()
    {
        BuildCoverage[] builds = [new(_now, 85, 78, 84), new(_now.AddHours(-1), 82, 70, 78)];

        var actual = new CoverageHistory(builds).DrawByBuild().ToString();

        actual.Should()
            .StartWith("""<svg xmlns="http://www.w3.org/2000/svg" width="250" height="120" """)
            .And.Contain("""<line x1="112" y1="10" x2="112" y2="90" stroke="#8c959f" />""")
            .And.Contain("""<line x1="112" y1="30" x2="116" y2="30" stroke="#8c959f" />""")
            .And.Contain("""<text x="119" y="34" fill="#6e7781" text-anchor="start" font-weight="400">84%</text>""");
    }

    [Fact]
    public void DrawByBuild_Should_ListLatestCoverageWithColorsAtEqualDistances()
    {
        BuildCoverage[] builds = [new(_now, 85, 78, 84), new(_now.AddHours(-1), 82, 70, 78)];

        var actual = new CoverageHistory(builds).DrawByBuild().ToString();

        actual.Should()
            .Contain("""<circle cx="156" cy="32" r="4" fill="#2da44e" />""")
            .And.Contain("""<text x="165" y="36" fill="#6e7781" text-anchor="start" font-weight="600">Lines 85%</text>""")
            .And.Contain("""<circle cx="156" cy="50" r="4" fill="#bf3989" />""")
            .And.Contain("""<text x="165" y="54" fill="#6e7781" text-anchor="start" font-weight="600">Methods 84%</text>""")
            .And.Contain("""<circle cx="156" cy="68" r="4" fill="#8250df" />""")
            .And.Contain("""<text x="165" y="72" fill="#6e7781" text-anchor="start" font-weight="600">Branches 78%</text>""");
    }

    [Fact]
    public void DrawByBuild_Should_LabelStartOfLines()
    {
        BuildCoverage[] builds = [new(_now, 85, 78, 84), new(_now.AddHours(-1), 82, 70, 78)];

        var actual = new CoverageHistory(builds).DrawByBuild().ToString();

        actual.Should()
            .Contain("""<text x="76" y="54" fill="#6e7781" text-anchor="end" font-weight="600">82%</text>""")
            .And.Contain("""<text x="76" y="74" fill="#6e7781" text-anchor="end" font-weight="600">78%</text>""")
            .And.Contain("""<text x="76" y="94" fill="#6e7781" text-anchor="end" font-weight="600">70%</text>""");
    }

    [Theory]
    [InlineData(73, 70, 85, 84.5, 97.5, 14)]
    [InlineData(70, 73, 85, 97.5, 84.5, 14)]
    [InlineData(84.7, 70, 85, 24.3, 94, 11.3)]
    [InlineData(90, 90, 90, 11, 24, 37)]
    public void DrawByBuild_Should_MoveLabelsOfCloseValuesApart(double lines, double branches, double methods, double linesY, double branchesY, double methodsY)
    {
        var build = new BuildCoverage(_now, lines, branches, methods);

        var actual = new CoverageHistory([build]).DrawByBuild().ToString();

        actual.Should()
            .Contain($"""y="{linesY}" fill="#6e7781" text-anchor="end" font-weight="600">{lines}%<""")
            .And.Contain($"""y="{branchesY}" fill="#6e7781" text-anchor="end" font-weight="600">{branches}%<""")
            .And.Contain($"""y="{methodsY}" fill="#6e7781" text-anchor="end" font-weight="600">{methods}%<""");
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
    public void DrawByDay_Should_ShowLastBuildOfEachDayOfLast3Months()
    {
        BuildCoverage[] builds =
        [
            new(_now.AddDays(-92), 50, 50, 50),
            new(_now.AddDays(-90).AddMinutes(-1), 82, 70, 78),
            new(_now.AddDays(-2).AddHours(-2), 10, 10, 10),
            new(_now.AddDays(-2).AddMinutes(-1), 82, 70, 78),
            new(_now.AddMinutes(-1), 85, 78, 84),
        ];

        var actual = new CoverageHistory(builds).DrawByDay(_now).ToString();

        actual.Should().Contain("""width="799" """).And.Contain("""points="84,50 90.3,50 """).And.Contain("""640.4,50 646.7,50 653,10" """).And.Contain("""x2="653" y2="90" """);
    }

    [Fact]
    public void DrawByDay_Should_LabelLinesWhereTheyStart()
    {
        var build = new BuildCoverage(_now, 90, 80, 85);

        var actual = new CoverageHistory([build]).DrawByDay(_now).ToString();

        actual.Should().Contain("""<text x="645" y="14" fill="#6e7781" text-anchor="end" font-weight="600">90%</text>""");
    }

    [Fact]
    public void DrawByDay_Should_ShowDatesEveryTwoWeeksBeforeToday()
    {
        var build = new BuildCoverage(_now, 90, 80, 85);

        var actual = new CoverageHistory([build]).DrawByDay(_now);

        actual.Elements().Count(static e => e.Attribute("y2")?.Value == "94").Should().Be(91);
        actual.Elements().Where(static e => e.Attribute("text-anchor")?.Value == "middle").Select(static e => e.Value)
            .Should().Equal("Oct 6", "Oct 20", "Nov 3", "Nov 17", "Dec 1", "Dec 15", "Dec 29");
    }
}
