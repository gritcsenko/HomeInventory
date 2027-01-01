using System.Xml.Linq;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class ActivityPanelTests
{
    private static readonly DateTimeOffset _now = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    private static readonly Account _ann = new("ann", "User");
    private static readonly Account _owner = new("gritcsenko", "User");
    private static readonly Account _renovate = new("renovate[bot]", "Bot");

    private static readonly RepositoryActivity _nothing = new([], [], [], []);

    [Fact]
    public void Draw_Should_DescribePanel()
    {
        var actual = Draw(_nothing);

        actual.Should()
            .StartWith("""<svg xmlns="http://www.w3.org/2000/svg" width="815" height="739" role="img" aria-label="Repository activity" font-family="sans-serif" font-weight="600">""")
            .And.Contain("<title>Repository activity</title>");
    }

    [Fact]
    public void Draw_Should_CountContributionsOfLast3Months()
    {
        var firstDay = new DateTimeOffset(2026, 9, 30, 0, 0, 0, TimeSpan.Zero);
        var activity = _nothing with
        {
            Issues = [new(_ann, firstDay, ClosedAt: null, Labels: []), new(_ann, firstDay.AddTicks(-1), ClosedAt: null, Labels: []), PullRequest(_renovate, 1)],
            Events = [Event(_ann, 2, "push"), Event(_ann, 2, "force_push"), Event(_ann, 2, "pr_merge"), Event(_ann, 2, "merge_queue_merge"), Event(_ann, 2, "branch_creation")],
        };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="12" y="30" font-size="14" fill="#e5399b" text-anchor="start">6 Contributions</text>""")
            .And.Contain("""<text x="12" y="48" font-size="12" fill="#6e7781" text-anchor="start">in the last 3 months</text>""");
    }

    [Fact]
    public void Draw_Should_ShowDaysOfWeekInRows()
    {
        const string wednesdayOfFirstWeek = """<rect x="674" y="52" width="8" height="8" rx="1" fill="#8c959f" fill-opacity="0.15" />""";
        const string sundayOfSecondWeek = """<rect x="683" y="25" width="8" height="8" rx="1" fill="#8c959f" fill-opacity="0.15" />""";
        const string tuesdayOfLastWeek = """<rect x="791" y="43" width="8" height="8" rx="1" fill="#8c959f" fill-opacity="0.15" />""";

        var actual = Draw(_nothing);

        actual.Should()
            .ContainAll(wednesdayOfFirstWeek, sundayOfSecondWeek, tuesdayOfLastWeek)
            .And.NotContain("""<rect x="674" y="43" """)
            .And.NotContain("""<rect x="791" y="52" """);
    }

    [Fact]
    public void Draw_Should_NameMonthsAboveTheirFirstSunday()
    {
        var actual = Draw(_nothing);

        actual.Should()
            .Contain("""<text x="685" y="17.5" font-size="9" fill="#6e7781" text-anchor="start">Oct</text>""")
            .And.Contain("""<text x="721" y="17.5" font-size="9" fill="#6e7781" text-anchor="start">Nov</text>""")
            .And.Contain("""<text x="766" y="17.5" font-size="9" fill="#6e7781" text-anchor="start">Dec</text>""")
            .And.NotContain(">Sep</text>");
    }

    [Fact]
    public void Draw_Should_SeparateMonthsWithLinesAroundSquares()
    {
        var actual = Draw(_nothing);

        actual.Should()
            .Contain("""<polyline points="718.5,87 718.5,10" fill="none" stroke="#8c959f" stroke-width="1" />""")
            .And.Contain("""<polyline points="754.5,87 754.5,42.5 763.5,42.5 763.5,10" fill="none" stroke="#8c959f" stroke-width="1" />""");
    }

    [Fact]
    public void Draw_Should_StartMonthLineAtSquares_When_MonthStartsInFirstWeek()
    {
        var actual = Draw(_nothing);

        actual.Should().Contain("""<polyline points="673.5,60.5 682.5,60.5 682.5,10" """);
    }

    [Fact]
    public void Draw_Should_EndMonthLineAtSquares_When_MonthStartsInLastWeek()
    {
        var newYear = new DateTimeOffset(2027, 1, 1, 10, 0, 0, TimeSpan.Zero);

        var actual = Draw(_nothing, newYear);

        actual.Should().Contain("""<polyline points="790.5,87 790.5,69.5 799.5,69.5" """);
    }

    [Fact]
    public void Draw_Should_EndMonthLinesOfAccountsAtTopSquares()
    {
        var activity = _nothing with { Issues = [Issue(_ann, 0)] };

        var actual = Draw(activity);

        actual.Should().Contain("""<polyline points="240.5,523 240.5,478.5 249.5,478.5 249.5,461" fill="none" stroke="#8c959f" stroke-width="1" />""");
    }

    [Theory]
    [InlineData(1, "0.4")]
    [InlineData(4, "0.4")]
    [InlineData(5, "0.6")]
    [InlineData(14, "0.6")]
    [InlineData(15, "0.8")]
    [InlineData(49, "0.8")]
    [InlineData(50, "1")]
    public void Draw_Should_ShadeDaysInSteps(int contributions, string opacity)
    {
        var activity = _nothing with { Issues = [.. Enumerable.Repeat(Issue(_ann, 0), contributions)] };

        var actual = Draw(activity);

        actual.Should().Contain($"""<rect x="791" y="43" width="8" height="8" rx="1" fill="#8c959f" fill-opacity="{opacity}" />""");
    }

    [Fact]
    public void Draw_Should_DivideDayBetweenContributors()
    {
        var activity = _nothing with { Issues = [Issue(_renovate, 0), Issue(_renovate, 0), Issue(_ann, 0), Issue(_owner, 0)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<rect x="791" y="43" width="2" height="8" rx="1" fill="#8c959f" fill-opacity="0.4" />""")
            .And.Contain("""<rect x="793" y="43" width="2" height="8" rx="1" fill="#318ae2" fill-opacity="0.4" />""")
            .And.Contain("""<rect x="795" y="43" width="4" height="8" rx="1" fill="#1ba690" fill-opacity="0.4" />""");
    }

    [Fact]
    public void Draw_Should_CountContributionAsToday_When_ClockOfGitHubIsAhead()
    {
        var midnight = new DateTimeOffset(2026, 12, 30, 0, 0, 0, TimeSpan.Zero);
        var activity = _nothing with { Issues = [new(_ann, midnight, ClosedAt: null, Labels: [])] };

        var actual = Draw(activity, midnight.AddSeconds(-1));

        actual.Should()
            .Contain(">1 Contributions</text>")
            .And.Contain("""<text x="96.5" y="145.5" font-size="11" fill="#54aeff" text-anchor="end">1</text>""");
    }

    [Theory]
    [InlineData(3, 2, "↑ +1 (50%)", "#2da44e")]
    [InlineData(1, 4, "↓ -3 (-75%)", "#cf222e")]
    [InlineData(2, 3, "↓ -1 (-33.3%)", "#cf222e")]
    [InlineData(2, 2, "0 (0%)", "#6e7781")]
    [InlineData(2, 0, "↑ +2", "#2da44e")]
    public void Draw_Should_CompareOpenedPullRequestsWithPrevious30Days(int current, int previous, string change, string color)
    {
        var activity = _nothing with { Issues = [.. Enumerable.Repeat(PullRequest(_ann, 1), current), .. Enumerable.Repeat(PullRequest(_ann, 59), previous), PullRequest(_ann, 60), Issue(_ann, 1)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="284.5" y="128.5" font-size="14" fill="#8250df" text-anchor="start">Pull Requests</text>""")
            .And.Contain("""<text x="530.5" y="128.5" font-size="11" fill="#6e7781" text-anchor="end">vs previous 30 days</text>""")
            .And.Contain("""<text x="284.5" y="145.5" font-size="11" fill="#d65cff" text-anchor="start">● Opened</text>""")
            .And.Contain($"""<text x="370.5" y="145.5" font-size="11" fill="#d65cff" text-anchor="end">{current}</text>""")
            .And.Contain($"""<text x="530.5" y="145.5" font-size="11" fill="{color}" text-anchor="end">{change}</text>""");
    }

    [Fact]
    public void Draw_Should_CompareClosedIssuesWithPrevious30Days()
    {
        var closed = Issue(_ann, 50) with { ClosedAt = DaysAgo(1) };
        var activity = _nothing with { Issues = [closed, closed, closed, closed with { ClosedAt = DaysAgo(31) }, Issue(_ann, 1), PullRequest(_ann, 1) with { ClosedAt = DaysAgo(1) }] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="10.5" y="159.5" font-size="11" fill="#4078c0" text-anchor="start">● Closed</text>""")
            .And.Contain("""<text x="96.5" y="159.5" font-size="11" fill="#4078c0" text-anchor="end">3</text>""")
            .And.Contain("""<text x="256.5" y="159.5" font-size="11" fill="#2da44e" text-anchor="end">↑ +2 (200%)</text>""");
    }

    [Fact]
    public void Draw_Should_ComparePushesOfPeopleAndBotsWithPrevious30Days()
    {
        var activity = _nothing with { Events = [Event(_ann, 1, "push"), Event(_ann, 1, "push"), Event(_ann, 1, "push"), Event(_renovate, 1, "push"), Event(_ann, 31, "push"), Event(_renovate, 31, "push"), Event(_renovate, 31, "push")] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="558.5" y="128.5" font-size="14" fill="#d1453b" text-anchor="start">Pushes</text>""")
            .And.Contain("""<text x="558.5" y="145.5" font-size="11" fill="#ff7b39" text-anchor="start">● People</text>""")
            .And.Contain("""<text x="644.5" y="145.5" font-size="11" fill="#ff7b39" text-anchor="end">3</text>""")
            .And.Contain("""<text x="804.5" y="145.5" font-size="11" fill="#2da44e" text-anchor="end">↑ +2 (200%)</text>""")
            .And.Contain("""<text x="558.5" y="159.5" font-size="11" fill="#8c959f" text-anchor="start">● Bots</text>""")
            .And.Contain("""<text x="644.5" y="159.5" font-size="11" fill="#8c959f" text-anchor="end">1</text>""")
            .And.Contain("""<text x="804.5" y="159.5" font-size="11" fill="#cf222e" text-anchor="end">↓ -1 (-50%)</text>""")
            .And.Contain("""<text x="558.5" y="173.5" font-size="11" fill="#6e7781" text-anchor="start">Total</text>""")
            .And.Contain("""<text x="644.5" y="173.5" font-size="11" fill="#6e7781" text-anchor="end">4</text>""")
            .And.Contain("""<text x="804.5" y="173.5" font-size="11" fill="#2da44e" text-anchor="end">↑ +1 (33.3%)</text>""");
    }

    [Fact]
    public void Draw_Should_DrawOpenedIssuesUpAndClosedIssuesDownOnLogScale()
    {
        var closed = Issue(_ann, 40) with { ClosedAt = DaysAgo(28) };
        var activity = _nothing with { Issues = [.. Enumerable.Repeat(Issue(_ann, 0), 5), Issue(_renovate, 0), Issue(_renovate, 0), closed] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="10.5" y="128.5" font-size="14" fill="#4078c0" text-anchor="start">Issues</text>""")
            .And.Contain("""<rect x="213.5" y="202.5" width="6" height="40" rx="1" fill="#54aeff" fill-opacity="1" />""")
            .And.Contain("""<rect x="213.5" y="186.5" width="6" height="16" rx="1" fill="#8c959f" fill-opacity="1" />""")
            .And.Contain("""<rect x="17.5" y="244.5" width="6" height="18" rx="1" fill="#4078c0" fill-opacity="1" />""")
            .And.NotContain("""height="0" """);
    }

    [Fact]
    public void Draw_Should_ShowOpenedAndClosedPullRequests()
    {
        var closed = PullRequest(_ann, 1) with { ClosedAt = DaysAgo(0) };
        var activity = _nothing with { Issues = [closed, PullRequest(_ann, 1)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="370.5" y="145.5" font-size="11" fill="#d65cff" text-anchor="end">2</text>""")
            .And.Contain("""<text x="370.5" y="159.5" font-size="11" fill="#8250df" text-anchor="end">1</text>""");
    }

    [Fact]
    public void Draw_Should_DivideDailyPushesBetweenPeopleAndBotsOnLogScale()
    {
        var activity = _nothing with { Events = [Event(_ann, 0, "push"), Event(_renovate, 0, "push"), Event(_renovate, 0, "push"), Event(_renovate, 0, "push")] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<rect x="761.5" y="270.5" width="6" height="28" rx="1" fill="#ff7b39" fill-opacity="1" />""")
            .And.Contain("""<rect x="761.5" y="186.5" width="6" height="84" rx="1" fill="#8c959f" fill-opacity="1" />""");
    }

    [Fact]
    public void Draw_Should_DrawAxesOfDailyIssuesInBothDirections()
    {
        var activity = _nothing with { Issues = [Issue(_ann, 0), Issue(_ann, 0), Issue(_renovate, 0)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<rect x="10.5" y="243" width="216.5" height="1" rx="1" fill="#8c959f" fill-opacity="0.5" />""")
            .And.Contain("""<text x="230" y="246.5" font-size="9" fill="#6e7781" text-anchor="start">0</text>""")
            .And.Contain("""<rect x="223" y="186.5" width="1" height="57" rx="1" fill="#8c959f" fill-opacity="0.5" />""")
            .And.Contain("""<rect x="223" y="214.5" width="4" height="1" rx="1" fill="#8c959f" fill-opacity="1" />""")
            .And.Contain("""<text x="230" y="218" font-size="9" fill="#6e7781" text-anchor="start">1</text>""")
            .And.Contain("""<rect x="223" y="243.5" width="1" height="57" rx="1" fill="#8c959f" fill-opacity="0.5" />""")
            .And.Contain("""<text x="230" y="303.5" font-size="9" fill="#6e7781" text-anchor="start">3</text>""");
    }

    [Fact]
    public void Draw_Should_LeaveOutNumbersOfDailyMarksThatAreTooClose()
    {
        var activity = _nothing with { Issues = [.. Enumerable.Repeat(Issue(_ann, 0), 150)] };

        var actual = XElement.Parse(Draw(activity));

        actual.Elements().Where(static e => e.Attribute("x")?.Value == "230").Select(static e => e.Value).Should().Equal("0", "3", "10", "30", "100", "3", "10", "30", "100");
        actual.Elements().Count(static e => e.Attribute("x")?.Value == "223" && e.Attribute("width")?.Value == "4").Should().Be(10);
    }

    [Fact]
    public void Draw_Should_NameBotsAndDifferencesUnderNumbersOfIssues()
    {
        var actual = Draw(_nothing);

        actual.Should()
            .Contain("""<text x="10.5" y="173.5" font-size="11" fill="#8c959f" text-anchor="start">● Bots</text>""")
            .And.Contain("""<text x="85.5" y="173.5" font-size="11" fill="#6e7781" text-anchor="start">Difference:</text>""")
            .And.Contain("""<text x="150.5" y="173.5" font-size="11" fill="#2da44e" text-anchor="start">● Daily</text>""")
            .And.Contain("""<text x="256.5" y="173.5" font-size="11" fill="#ff7b39" text-anchor="end">● Running</text>""");
    }

    [Fact]
    public void Draw_Should_DrawRunningDifferenceOfOpenedAndClosedIssues()
    {
        var closed = Issue(_ann, 40) with { ClosedAt = DaysAgo(28) };
        var activity = _nothing with { Issues = [Issue(_ann, 0), Issue(_ann, 0), Issue(_renovate, 0), closed] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<polyline points="13.5,243.5 20.5,272 27.5,272 """)
            .And.Contain(""" 209.5,272 216.5,198.3" fill="none" stroke="#ff7b39" stroke-width="1.5" stroke-linejoin="round" />""");
    }

    [Fact]
    public void Draw_Should_FitRunningDifferenceIntoScale()
    {
        var activity = _nothing with { Issues = [Issue(_ann, 1), Issue(_ann, 0), Issue(_ann, 0)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain(""" 209.5,215 216.5,186.5" fill="none" stroke="#ff7b39" """)
            .And.Contain("""<rect x="206.5" y="215" width="6" height="27.5" rx="1" fill="#54aeff" fill-opacity="1" />""");
    }

    [Fact]
    public void Draw_Should_DrawRunningDifferenceAtZero_When_NothingHappened()
    {
        var actual = Draw(_nothing);

        actual.Should()
            .Contain("""<polyline points="13.5,243.5 20.5,243.5 """)
            .And.NotContain("NaN");
    }

    [Fact]
    public void Draw_Should_DrawDailyDifferenceOfDaysWithOpenedOrClosedIssues()
    {
        var closed = Issue(_ann, 40) with { ClosedAt = DaysAgo(28) };
        var openedAndClosed = Issue(_ann, 10) with { ClosedAt = DaysAgo(10) };
        var activity = _nothing with { Issues = [Issue(_ann, 0), Issue(_ann, 0), Issue(_renovate, 0), openedAndClosed, closed] };

        var actual = XElement.Parse(Draw(activity));

        actual.Elements().Where(static e => e.Name.LocalName == "circle").Select(static e => e.ToString(SaveOptions.OmitDuplicateNamespaces)).Should().Equal(
            """<circle cx="20.5" cy="272" r="2" fill="#2da44e" xmlns="http://www.w3.org/2000/svg" />""",
            """<circle cx="146.5" cy="243.5" r="2" fill="#2da44e" xmlns="http://www.w3.org/2000/svg" />""",
            """<circle cx="216.5" cy="186.5" r="2" fill="#2da44e" xmlns="http://www.w3.org/2000/svg" />""");
    }

    [Fact]
    public void Draw_Should_CountOpenIssuesOfMostCommonTypes()
    {
        var bug = Issue(_ann, 90) with { Type = new("Bug") };
        var task = Issue(_ann, 90) with { Type = new("Task") };
        var activity = _nothing with { OpenIssues = [bug, task, task, task, task, Issue(_ann, 90), Issue(_ann, 90), PullRequest(_ann, 1), bug with { Type = new("C") }, bug with { Type = new("D") }] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="10.5" y="340" font-size="14" fill="#4078c0" text-anchor="start">Open Issues by Type</text>""")
            .And.Contain("""<text x="10.5" y="360" font-size="11" fill="#6e7781" text-anchor="start">Task</text>""")
            .And.Contain("""<rect x="74.5" y="352" width="124" height="8" rx="1" fill="#4078c0" fill-opacity="0.15" />""")
            .And.Contain("""<rect x="74.5" y="369" width="62" height="8" rx="1" fill="#4078c0" fill-opacity="1" />""")
            .And.Contain("""<text x="256.5" y="377" font-size="11" fill="#6e7781" text-anchor="end">2</text>""")
            .And.Contain("""y="394" font-size="11" fill="#6e7781" text-anchor="start">Bug</text>""")
            .And.Contain("""y="411" font-size="11" fill="#6e7781" text-anchor="start">C</text>""")
            .And.NotContain(">D</text>");
    }

    [Fact]
    public void Draw_Should_CountIssuesOfMostCommonTypesClosedInLast30Days()
    {
        var bug = Issue(_ann, 90) with { ClosedAt = DaysAgo(29), Type = new("Bug") };
        var activity = _nothing with { Issues = [bug, bug, bug with { Type = null }, bug with { ClosedAt = DaysAgo(30), Type = new("Task") }, bug with { ClosedAt = null, Type = new("Feature") }, PullRequest(_ann, 1) with { ClosedAt = DaysAgo(1) }] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="284.5" y="340" font-size="14" fill="#4078c0" text-anchor="start">Closed Issues by Type</text>""")
            .And.Contain("""<text x="530.5" y="340" font-size="11" fill="#6e7781" text-anchor="end">30 days</text>""")
            .And.Contain("""<text x="284.5" y="360" font-size="11" fill="#6e7781" text-anchor="start">Bug</text>""")
            .And.Contain("""<text x="530.5" y="360" font-size="11" fill="#6e7781" text-anchor="end">2</text>""")
            .And.Contain("""<text x="284.5" y="377" font-size="11" fill="#6e7781" text-anchor="start">No type</text>""")
            .And.Contain("""<text x="530.5" y="377" font-size="11" fill="#6e7781" text-anchor="end">1</text>""")
            .And.NotContain(">Task<")
            .And.NotContain(">Feature<");
    }

    [Fact]
    public void Draw_Should_CountAreasOfPullRequestsMergedInLast30Days()
    {
        var merged = Merged(_ann, 60);
        var backEnd = merged with { Labels = [new("bug"), new("area | back end")] };
        var activity = _nothing with
        {
            Issues =
            [
                backEnd,
                backEnd with { Labels = [new("area | CI/CD"), new("area | back end")] },
                merged with { Labels = [new("bug")] },
                merged with { Labels = [new("area | old")], PullRequest = new(DaysAgo(30)) },
                PullRequest(_ann, 1) with { Labels = [new("area | open")] },
                Issue(_ann, 1) with { Labels = [new("area | issue")] },
            ],
        };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="558.5" y="340" font-size="14" fill="#8250df" text-anchor="start">Merged PRs by Area</text>""")
            .And.Contain("""<text x="804.5" y="340" font-size="11" fill="#6e7781" text-anchor="end">30 days</text>""")
            .And.Contain("""<text x="558.5" y="360" font-size="11" fill="#6e7781" text-anchor="start">Back end</text>""")
            .And.Contain("""<text x="804.5" y="360" font-size="11" fill="#6e7781" text-anchor="end">2</text>""")
            .And.Contain("""<text x="558.5" y="377" font-size="11" fill="#6e7781" text-anchor="start">CI/CD</text>""")
            .And.Contain("""<rect x="648.5" y="369" width="49" height="8" rx="1" fill="#8250df" fill-opacity="1" />""")
            .And.Contain("""<text x="558.5" y="394" font-size="11" fill="#6e7781" text-anchor="start">No area</text>""")
            .And.NotContainAny(">Old<", ">Open<", ">Issue<");
    }

    [Theory]
    [InlineData(3564, "59m 24s")]
    [InlineData(3600, "1h 0m")]
    [InlineData(86_340, "23h 59m")]
    [InlineData(90_000, "1d 1h")]
    public void Draw_Should_ShowMedianTimeToMergeOfContributor(int seconds, string expected)
    {
        var beforeFirstDay = new DateTimeOffset(2026, 9, 29, 23, 59, 59, TimeSpan.Zero);
        var slow = Merged(_ann, 900_000);
        var activity = _nothing with { Issues = [Merged(_ann, 1), Merged(_ann, seconds), slow, slow with { PullRequest = new(beforeFirstDay) }, Merged(_renovate, 60)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="12" y="556.5" font-size="11" fill="#6e7781" text-anchor="start">Median time to merge</text>""")
            .And.Contain($"""<text x="160" y="556.5" font-size="11" fill="#6e7781" text-anchor="start">{expected}</text>""")
            .And.Contain("""<text x="290" y="556.5" font-size="11" fill="#6e7781" text-anchor="start">1m 0s</text>""");
    }

    [Fact]
    public void Draw_Should_ShowDash_When_ContributorHasNoMergedPullRequests()
    {
        var activity = _nothing with { Issues = [PullRequest(_ann, 1)] };

        var actual = Draw(activity);

        actual.Should().Contain("""<text x="160" y="556.5" font-size="11" fill="#6e7781" text-anchor="start">–</text>""");
    }

    [Fact]
    public void Draw_Should_ShowLongerOfMiddleTimesToMerge_When_NumberOfPullRequestsIsEven()
    {
        var activity = _nothing with { Issues = [Merged(_ann, 60), Merged(_ann, 120), Merged(_ann, 180), Merged(_ann, 240)] };

        var actual = Draw(activity);

        actual.Should().Contain("""<text x="160" y="556.5" font-size="11" fill="#6e7781" text-anchor="start">3m 0s</text>""");
    }

    [Fact]
    public void Draw_Should_ShowFiveMostActiveContributorsWithPeopleFirst()
    {
        var people = Enumerable.Range(1, 5).Select(static i => new Account($"user{i}", "User")).AsReadOnly();
        var activity = _nothing with { Issues = [.. people.Prepend(_renovate).SelectMany(static (account, index) => Enumerable.Repeat(Issue(account, 0), 6 - index)), Issue(people.First(), 60), Issue(_ann, 100)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="12" y="466" font-size="14" fill="#3f7d3a" text-anchor="start">Contributors</text>""")
            .And.Contain("""<text x="12" y="484" font-size="12" fill="#6e7781" text-anchor="start">in the last 3 months</text>""")
            .And.Contain("""<text x="190" y="453.5" font-size="11" fill="#6e7781" text-anchor="start">user1</text>""")
            .And.Contain("""<text x="580" y="453.5" font-size="11" fill="#6e7781" text-anchor="start">user4</text>""")
            .And.Contain("""<text x="710" y="453.5" font-size="11" fill="#6e7781" text-anchor="start">renovate[bot]</text>""")
            .And.Contain("""<rect x="196" y="506" width="8" height="8" rx="1" fill="#8c959f" fill-opacity="0.4" />""")
            .And.Contain("""<rect x="277" y="479" width="8" height="8" rx="1" fill="#8c959f" fill-opacity="0.6" />""")
            .And.NotContain("user5")
            .And.NotContain(">ann<");
    }

    [Fact]
    public void Draw_Should_CountCommitsOfCodingAgentsAsContributions()
    {
        var activity = _nothing with
        {
            Issues = [Issue(_renovate, 1), Issue(_ann, 1)],
            Commits = [Commit(0, "claude"), Commit(0, "claude"), Commit(0, "claude"), Commit(2, "Copilot"), Commit(2, "Copilot"), Commit(1, "ann")],
        };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<rect x="290" y="445" width="8" height="8" rx="1" fill="#c94d04" fill-opacity="1" />""")
            .And.Contain("""<text x="320" y="453.5" font-size="11" fill="#6e7781" text-anchor="start">claude</text>""")
            .And.Contain("""<rect x="420" y="445" width="8" height="8" rx="1" fill="#af258d" fill-opacity="1" />""")
            .And.Contain("""<text x="450" y="453.5" font-size="11" fill="#6e7781" text-anchor="start">Copilot</text>""")
            .And.Contain("""<text x="580" y="453.5" font-size="11" fill="#6e7781" text-anchor="start">renovate[bot]</text>""")
            .And.Contain(">7 Contributions<");
    }

    [Fact]
    public void Draw_Should_CountCommitsOfContributorsInLast3Months()
    {
        var firstDay = new DateTimeOffset(2026, 9, 30, 0, 0, 0, TimeSpan.Zero);
        var commit = Commit(1, "ann");
        var activity = _nothing with
        {
            Issues = [Issue(_ann, 1), Issue(_renovate, 1)],
            Commits = [commit, Commit(1, "claude", "ann"), Commit(1, "renovate[bot]"), commit with { Parents = new(2) }, commit with { CommittedDate = firstDay }, commit with { CommittedDate = firstDay.AddTicks(-1) }],
        };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="160" y="540.5" font-size="11" fill="#6e7781" text-anchor="start">3 commits</text>""")
            .And.Contain("""<text x="290" y="540.5" font-size="11" fill="#6e7781" text-anchor="start">1 commits</text>""")
            .And.Contain("""<text x="420" y="540.5" font-size="11" fill="#6e7781" text-anchor="start">1 commits</text>""");
    }

    [Fact]
    public void Draw_Should_ShowPicturesOfContributors()
    {
        var activity = _nothing with { Commits = [Commit(1, "claude")] };

        var actual = Draw(activity, ("claude", "data:image/png;base64,AA=="));

        actual.Should()
            .Contain("""<image x="172" y="442" width="14" height="14" href="data:image/png;base64,AA==" style="clip-path: circle(50%)" />""")
            .And.Contain("""<text x="190" y="453.5" font-size="11" fill="#6e7781" text-anchor="start">claude</text>""");
    }

    [Fact]
    public void Draw_Should_IncludeCoverageChart()
    {
        var chart = Svg.Create(new(799, 120), "Lines 90%, branches 80%");

        var actual = new ActivityPanel(ActivityStatistics.Calculate(_nothing, _now), new Dictionary<string, string>()).Draw(chart);

        var group = actual.Elements().Last();
        group.Should().HaveAttributeWithValue("transform", "translate(5 611)");
        group.Elements().Should().ContainSingle().Which.Should().BeEquivalentTo(chart);
        actual.ToString().Should().Contain("""<text x="12" y="602" font-size="14" fill="#3f7d3a" text-anchor="start">Code Coverage in the Last 3 Months</text>""");
    }

    private static string Draw(RepositoryActivity activity, params IEnumerable<(string Login, string Picture)> avatars) => Draw(activity, _now, avatars);

    private static string Draw(RepositoryActivity activity, DateTimeOffset now, params IEnumerable<(string Login, string Picture)> avatars) =>
        new ActivityPanel(ActivityStatistics.Calculate(activity, now), avatars.ToDictionary()).Draw(Svg.Create(new(799, 120), "")).ToString();

    private static Issue PullRequest(Account user, int age) => Issue(user, age) with { PullRequest = new(MergedAt: null) };

    private static Issue Issue(Account user, int age) => new(user, DaysAgo(age), ClosedAt: null, Labels: []);

    private static RepositoryEvent Event(Account user, int age, string type) => new(user, type, DaysAgo(age));

    private static Issue Merged(Account user, int seconds) =>
        new(user, DaysAgo(1).AddSeconds(-seconds), DaysAgo(1), Labels: [], Type: null, new(DaysAgo(1)));

    private static Commit Commit(int age, params IEnumerable<string> authors) =>
        new(DaysAgo(age), new(1), new([.. authors.Select(static name => new CommitAuthor(name, name == _renovate.Login ? null : new(name, new("https://example.com/avatar"))))]));

    private static DateTimeOffset DaysAgo(int age) => _now.AddDays(-age).AddMinutes(-1);
}
