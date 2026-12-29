using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class ActivityPanelTests
{
    private static readonly DateTimeOffset _now = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    private static readonly Account _ann = new("ann", "User");
    private static readonly Account _renovate = new("renovate[bot]", "Bot");

    private static readonly RepositoryActivity _nothing = new([], [], [], []);

    [Fact]
    public void Draw_Should_CountContributionsOfLast30Days()
    {
        var activity = _nothing with
        {
            Issues = [Issue(_ann, 29), PullRequest(_renovate, 1), Issue(_ann, 30)],
            Events = [Event(_ann, 2, "push"), Event(_ann, 2, "force_push"), Event(_ann, 2, "pr_merge"), Event(_ann, 2, "merge_queue_merge"), Event(_ann, 2, "branch_creation"), Event(_ann, 30, "push")],
        };

        var actual = Draw(activity);

        actual.Should()
            .StartWith("""<svg xmlns="http://www.w3.org/2000/svg" width="815" height="665" font-family="sans-serif" font-weight="600" role="img" aria-label="Repository activity in the last 30 days">""")
            .And.Contain("<title>Repository activity in the last 30 days</title>")
            .And.Contain("""<text x="12" y="30" font-size="14" fill="#e5399b" text-anchor="start">6 Contributions in the Last 30 Days</text>""");
    }

    [Fact]
    public void Draw_Should_ShadeDaysByContributions()
    {
        var activity = _nothing with { Issues = [Issue(_ann, 0), Issue(_ann, 0), Issue(_ann, 1)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<rect x="530" y="20" width="8" height="8" rx="1" fill="#e5399b" fill-opacity="0.15" />""")
            .And.Contain("""<rect x="782" y="20" width="8" height="8" rx="1" fill="#e5399b" fill-opacity="0.675" />""")
            .And.Contain("""<rect x="791" y="20" width="8" height="8" rx="1" fill="#e5399b" fill-opacity="1" />""");
    }

    [Fact]
    public void Draw_Should_CountContributionAsToday_When_ClockOfGitHubIsAhead()
    {
        var activity = _nothing with { Issues = [new(_ann, _now.AddMinutes(1), ClosedAt: null)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain(">1 Contributions in the Last 30 Days</text>")
            .And.Contain("""<rect x="791" y="20" width="8" height="8" rx="1" fill="#e5399b" fill-opacity="1" />""");
    }

    [Theory]
    [InlineData(3, 2, "+1 (50%)", "↑ vs previous 30 days", "#2da44e")]
    [InlineData(1, 4, "-3 (-75%)", "↓ vs previous 30 days", "#cf222e")]
    [InlineData(2, 3, "-1 (-33.3%)", "↓ vs previous 30 days", "#cf222e")]
    [InlineData(2, 2, "0 (0%)", "vs previous 30 days", "#6e7781")]
    [InlineData(2, 0, "+2", "↑ vs previous 30 days", "#2da44e")]
    public void Draw_Should_ComparePullRequestsWithPrevious30Days(int current, int previous, string change, string trend, string color)
    {
        var activity = _nothing with { Issues = [.. Enumerable.Repeat(PullRequest(_ann, 1), current), .. Enumerable.Repeat(PullRequest(_ann, 59), previous), PullRequest(_ann, 60), Issue(_ann, 1)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain($"""<text x="284.5" y="82.5" font-size="14" fill="#8250df" text-anchor="start">{current} Pull Requests Opened</text>""")
            .And.Contain($"""<text x="284.5" y="113.5" font-size="12" fill="#6e7781" text-anchor="start">{change}</text>""")
            .And.Contain($"""<text x="530.5" y="113.5" font-size="12" fill="{color}" text-anchor="end">{trend}</text>""");
    }

    [Fact]
    public void Draw_Should_CompareRatioOfOpenedToClosedIssues()
    {
        var closed = Issue(_ann, 50) with { ClosedAt = DaysAgo(1) };
        var activity = _nothing with { Issues = [closed, closed, closed, Issue(_ann, 1), Issue(_ann, 1), PullRequest(_ann, 1)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="10.5" y="82.5" font-size="14" fill="#4078c0" text-anchor="start">0.67 Opened/Closed Issue Ratio</text>""")
            .And.Contain("""<text x="10.5" y="113.5" font-size="12" fill="#6e7781" text-anchor="start">+0.67</text>""");
    }

    [Fact]
    public void Draw_Should_ComparePushesWithPrevious30Days()
    {
        var activity = _nothing with { Events = [Event(_ann, 1, "push"), Event(_renovate, 1, "push"), Event(_ann, 31, "push")] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="558.5" y="82.5" font-size="14" fill="#d1453b" text-anchor="start">2 Pushes</text>""")
            .And.Contain("""<text x="558.5" y="113.5" font-size="12" fill="#6e7781" text-anchor="start">+1 (100%)</text>""");
    }

    [Fact]
    public void Draw_Should_StackDailyIssuesOfBotsOnPeople()
    {
        var closed = Issue(_ann, 40) with { ClosedAt = DaysAgo(28) };
        var activity = _nothing with { Issues = [Issue(_ann, 0), Issue(_ann, 0), Issue(_renovate, 0), closed] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="10.5" y="162.5" font-size="14" fill="#4078c0" text-anchor="start">Issues</text>""")
            .And.Contain("""<text x="256.5" y="154.5" font-size="11" fill="#54aeff" text-anchor="end">● Opened 3</text>""")
            .And.Contain("""<text x="256.5" y="168.5" font-size="11" fill="#4078c0" text-anchor="end">● Closed 1</text>""")
            .And.Contain("""<text x="256.5" y="182.5" font-size="11" fill="#8c959f" text-anchor="end">● Bots</text>""")
            .And.Contain("""<rect x="245.5" y="209.5" width="4" height="48" rx="1" fill="#54aeff" fill-opacity="1" />""")
            .And.Contain("""<rect x="245.5" y="185.5" width="4" height="24" rx="1" fill="#8c959f" fill-opacity="1" />""")
            .And.Contain("""<rect x="25.5" y="233.5" width="3" height="24" rx="1" fill="#4078c0" fill-opacity="1" />""")
            .And.NotContain("""height="0" """);
    }

    [Fact]
    public void Draw_Should_ShowOpenedAndClosedPullRequests()
    {
        var closed = PullRequest(_ann, 1) with { ClosedAt = DaysAgo(0) };
        var activity = _nothing with { Issues = [closed, PullRequest(_ann, 1)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="530.5" y="154.5" font-size="11" fill="#d65cff" text-anchor="end">● Opened 2</text>""")
            .And.Contain("""<text x="530.5" y="168.5" font-size="11" fill="#8250df" text-anchor="end">● Closed 1</text>""");
    }

    [Fact]
    public void Draw_Should_ShowDailyPushesOfPeopleAndBots()
    {
        var activity = _nothing with { Events = [Event(_ann, 0, "push"), Event(_renovate, 0, "push"), Event(_renovate, 0, "push")] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="558.5" y="162.5" font-size="14" fill="#d1453b" text-anchor="start">Pushes</text>""")
            .And.Contain("""<text x="804.5" y="154.5" font-size="11" fill="#ff7b39" text-anchor="end">● People 1</text>""")
            .And.Contain("""<text x="804.5" y="168.5" font-size="11" fill="#8c959f" text-anchor="end">● Bots 2</text>""")
            .And.Contain("""<rect x="793.5" y="233.5" width="7" height="24" rx="1" fill="#ff7b39" fill-opacity="1" />""");
    }

    [Fact]
    public void Draw_Should_CountOpenIssuesOfMostCommonTypes()
    {
        var bug = Issue(_ann, 90) with { Type = new("Bug") };
        var task = Issue(_ann, 90) with { Type = new("Task") };
        var activity = _nothing with { OpenIssues = [bug, task, task, task, task, Issue(_ann, 90), Issue(_ann, 90), PullRequest(_ann, 1), bug with { Type = new("C") }, bug with { Type = new("D") }] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="284.5" y="292" font-size="14" fill="#4078c0" text-anchor="start">Open Issues by Type</text>""")
            .And.Contain("""<text x="284.5" y="312" font-size="11" fill="#6e7781" text-anchor="start">Task</text>""")
            .And.Contain("""<rect x="348.5" y="304" width="124" height="8" rx="1" fill="#4078c0" fill-opacity="0.15" />""")
            .And.Contain("""<rect x="348.5" y="321" width="62" height="8" rx="1" fill="#4078c0" fill-opacity="1" />""")
            .And.Contain("""<text x="530.5" y="329" font-size="11" fill="#6e7781" text-anchor="end">2</text>""")
            .And.Contain("""y="346" font-size="11" fill="#6e7781" text-anchor="start">Bug</text>""")
            .And.Contain("""y="363" font-size="11" fill="#6e7781" text-anchor="start">C</text>""")
            .And.NotContain(">D</text>");
    }

    [Theory]
    [InlineData(3564, "59m 24s")]
    [InlineData(3600, "1h 0m")]
    [InlineData(86_340, "23h 59m")]
    [InlineData(90_000, "1d 1h")]
    public void Draw_Should_ShowMedianTimeToMerge(int seconds, string expected)
    {
        var activity = _nothing with { Issues = [Merged(_ann, 1), Merged(_ann, seconds), Merged(_ann, 900_000), Merged(_ann, 900_000) with { PullRequest = new(DaysAgo(30)) }, Merged(_renovate, seconds / 2)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="558.5" y="292" font-size="14" fill="#8250df" text-anchor="start">Median Time to Merge</text>""")
            .And.Contain($"""y="312" font-size="11" fill="#6e7781" text-anchor="end">{expected}</text>""")
            .And.Contain("""<rect x="622.5" y="321" width="62" height="8" rx="1" fill="#8c959f" fill-opacity="1" />""");
    }

    [Fact]
    public void Draw_Should_ShowLongerOfMiddleTimesToMerge_When_NumberOfPullRequestsIsEven()
    {
        var activity = _nothing with { Issues = [Merged(_ann, 60), Merged(_ann, 120), Merged(_ann, 180), Merged(_ann, 240)] };

        var actual = Draw(activity);

        actual.Should().Contain("""y="312" font-size="11" fill="#6e7781" text-anchor="end">3m 0s</text>""");
    }

    [Fact]
    public void Draw_Should_ShowTopCommittersWithAvatars()
    {
        var activity = _nothing with
        {
            Commits = [Commit(1, "ann"), Commit(1, "claude", "ann"), Commit(1, "No Account"), Commit(1, "ann") with { Parents = new(2) }],
        };

        var actual = Draw(activity, ("claude", "data:image/png;base64,AA=="));

        actual.Should()
            .Contain("""<text x="10.5" y="292" font-size="14" fill="#3f7d3a" text-anchor="start">Top Committers</text>""")
            .And.Contain("""<text x="28.5" y="312" font-size="11" fill="#6e7781" text-anchor="start">ann</text>""")
            .And.Contain("""<text x="256.5" y="312" font-size="11" fill="#6e7781" text-anchor="end">2</text>""")
            .And.Contain("""<rect x="112.5" y="321" width="43" height="8" rx="1" fill="#2da44e" fill-opacity="1" />""")
            .And.Contain("""y="329" font-size="11" fill="#6e7781" text-anchor="start">No Account</text>""")
            .And.Contain("""<image x="10.5" y="335" width="14" height="14" style="clip-path: circle(50%)" href="data:image/png;base64,AA==" />""");
    }

    [Fact]
    public void Draw_Should_ShowDaysOfFiveTopContributors()
    {
        var accounts = Enumerable.Range(1, 6).Select(static i => new Account($"user{i}", "User")).AsReadOnly();
        var activity = _nothing with { Issues = [.. accounts.SelectMany(static (account, index) => Enumerable.Repeat(Issue(account, 0), 6 - index)), Issue(accounts.First(), 15), Issue(_renovate, 0)] };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<rect x="0.5" y="388.5" width="814" height="48" """)
            .And.Contain("""<text x="12" y="417.5" font-size="14" fill="#3f7d3a" text-anchor="start">Top Contributors</text>""")
            .And.Contain("""<text x="160" y="406.5" font-size="11" fill="#3f7d3a" text-anchor="start">user1</text>""")
            .And.Contain("""<text x="680" y="406.5" font-size="11" fill="#3f7d3a" text-anchor="start">user5</text>""")
            .And.Contain("""<rect x="258" y="412.5" width="6" height="6" rx="1" fill="#2da44e" fill-opacity="1" />""")
            .And.Contain("""<rect x="258" y="419.5" width="6" height="6" rx="1" fill="#2da44e" fill-opacity="1" />""")
            .And.NotContain("user6")
            .And.NotContain("""y="406.5" font-size="11" fill="#3f7d3a" text-anchor="start">renovate[bot]""");
    }

    [Fact]
    public void Draw_Should_CountCommitsOfCodingAgentsAsActivityOfBots()
    {
        var activity = _nothing with
        {
            Issues = [Issue(_renovate, 1), Issue(_ann, 1)],
            Commits = [Commit(0, "claude"), Commit(0, "claude"), Commit(0, "claude"), Commit(2, "Copilot"), Commit(2, "Copilot"), Commit(1, "ann")],
        };

        var actual = Draw(activity);

        actual.Should()
            .Contain("""<text x="12" y="475.5" font-size="14" fill="#6e7781" text-anchor="start">Bots</text>""")
            .And.Contain("""<text x="160" y="464.5" font-size="11" fill="#6e7781" text-anchor="start">claude</text>""")
            .And.Contain("""<text x="290" y="464.5" font-size="11" fill="#6e7781" text-anchor="start">Copilot</text>""")
            .And.Contain("""<text x="420" y="464.5" font-size="11" fill="#6e7781" text-anchor="start">renovate[bot]</text>""")
            .And.NotContain("""<text x="550" y="464.5" """)
            .And.Contain(">2 Contributions in the Last 30 Days<");
    }

    [Fact]
    public void Draw_Should_IncludeCoverageChart()
    {
        var chart = Svg.Create(new(799, 120), "Lines 90%, branches 80%", []);

        var actual = new ActivityPanel(ActivityStatistics.Calculate(_nothing, _now), new Dictionary<string, string>()).Draw(chart);

        var group = actual.Elements().Last();
        group.Should().HaveAttributeWithValue("transform", "translate(5 537)");
        group.Elements().Should().ContainSingle().Which.Should().BeEquivalentTo(chart);
        actual.ToString().Should().Contain("""<text x="12" y="528" font-size="14" fill="#3f7d3a" text-anchor="start">Code Coverage in the Last 30 Days</text>""");
    }

    private static string Draw(RepositoryActivity activity, params IEnumerable<(string Login, string Picture)> avatars) =>
        new ActivityPanel(ActivityStatistics.Calculate(activity, _now), avatars.ToDictionary()).Draw(Svg.Create(new(799, 120), "", [])).ToString();

    private static Issue PullRequest(Account user, int age) => Issue(user, age) with { PullRequest = new(MergedAt: null) };

    private static Issue Issue(Account user, int age) => new(user, DaysAgo(age), ClosedAt: null);

    private static RepositoryEvent Event(Account user, int age, string type) => new(user, type, DaysAgo(age));

    private static Issue Merged(Account user, int seconds) =>
        new(user, DaysAgo(1).AddSeconds(-seconds), DaysAgo(1), Type: null, new(DaysAgo(1)));

    private static Commit Commit(int age, params IEnumerable<string> authors) =>
        new(DaysAgo(age), new(1), new([.. authors.Select(static name => new CommitAuthor(name, name.Contains(' ', StringComparison.Ordinal) ? null : new(name, new("https://example.com/avatar"))))]));

    private static DateTimeOffset DaysAgo(int age) => _now.AddDays(-age).AddMinutes(-1);
}
