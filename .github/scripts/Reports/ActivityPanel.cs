using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the activity of a repository in the last 30 days as an SVG panel.</summary>
public sealed class ActivityPanel(DateTimeOffset now)
{
    public XElement Draw(RepositoryActivity activity, XElement coverageChart)
    {
        var pushes = activity.Events.Where(static e => e.IsPush).Select(e => new Contribution(e.Actor, Age(e.Timestamp))).ToArray();
        var pullRequests = activity.Issues.Where(static issue => issue.PullRequest is not null).ToArray();
        var openedPullRequests = Opened(pullRequests).ToArray();
        var issues = activity.Issues.Where(static issue => issue.PullRequest is null).ToArray();
        var openedIssues = Opened(issues).ToArray();
        var closedIssues = Closed(issues).ToArray();
        var authored = activity.Commits
            .Where(static commit => !commit.IsMerge)
            .SelectMany(static commit => commit.Authors.Nodes, (commit, author) => (author.Login, Age: Age(commit.CommittedDate)))
            .ToArray();
        var committers = MostCommon(authored.Select(static author => author.Login), "#2da44e");
        var codingAgents = authored
            .Where(static author => author.Login is "claude" or "Copilot")
            .Select(static author => new Contribution(new(author.Login, "Bot"), author.Age));
        var types = activity.OpenIssues
            .Where(static issue => issue.PullRequest is null)
            .Select(static issue => issue.Type?.Name ?? "No type");
        var contributions = Opened(activity.Issues).Concat(pushes).ThisMonth();
        return Svg.Image(814, 665, "Repository activity in the last 30 days", [("font-family", "sans-serif"), ("font-weight", 600)],
            Shapes.Box(0.5, 0.5, 813, 48),
            Shapes.Text($"{contributions.Count} Contributions in the Last 30 Days", 12, 30, 14, "#e5399b"),
            Shapes.Heatmap(contributions.PerDay(), 530, 20, 9, "#e5399b"),
            Shapes.Summary(0.5, "#4078c0", "Opened/Closed Issue Ratio", Ratio(openedIssues.ThisMonth().Count, closedIssues.ThisMonth().Count), Ratio(openedIssues.MonthBefore().Count, closedIssues.MonthBefore().Count)),
            Shapes.Summary(274.5, "#8250df", "Pull Requests Opened", openedPullRequests.ThisMonth().Count, openedPullRequests.MonthBefore().Count),
            Shapes.Summary(547.5, "#d1453b", "Pushes", pushes.ThisMonth().Count, pushes.MonthBefore().Count),
            Shapes.OpenedAndClosed(0.5, "Issues", openedIssues, closedIssues, "#54aeff", "#4078c0"),
            Shapes.OpenedAndClosed(274.5, "Pull Requests", openedPullRequests, [.. Closed(pullRequests)], "#d65cff", "#8250df"),
            Shapes.Box(547.5, 138, 266, 120),
            Shapes.Text("Pushes", 557.5, 162, 14, "#d1453b"),
            Shapes.Text($"● People {pushes.ThisMonth().People().Count}", 803.5, 154, 11, "#ff7b39", "end"),
            Shapes.Text($"● Bots {pushes.ThisMonth().Bots().Count}", 803.5, 168, 11, Shapes.BotColor, "end"),
            Shapes.DailyBars(pushes, 560.5, 7, pushes.PerDay().Max(), "#ff7b39"),
            Shapes.HorizontalBars(0.5, "Top Committers", "#3f7d3a", committers, nameX: 28, barX: 112),
            committers.Index()
                .Where(committer => activity.Avatars.ContainsKey(committer.Item.Name))
                .Select(committer => Shapes.Avatar(activity.Avatars[committer.Item.Name], 10.5, 301 + (committer.Index * 17))),
            Shapes.HorizontalBars(274.5, "Open Issues by Type", "#4078c0", MostCommon(types, "#4078c0")),
            Shapes.HorizontalBars(547.5, "Median Time to Merge", "#8250df", MeasureTimeToMerge(pullRequests)),
            Shapes.MostActive(388.5, "Top Contributors", "#3f7d3a", "#2da44e", contributions.People()),
            Shapes.MostActive(446.5, "Bots", Shapes.MutedColor, Shapes.BotColor, contributions.Bots().Concat(codingAgents)),
            Shapes.Box(0.5, 504.5, 813, 160),
            Shapes.Text("Code Coverage in the Last 30 Days", 12, 528, 14, "#3f7d3a"),
            Svg.Element("g", [("transform", "translate(5 537)")], coverageChart));
    }

    private static double Ratio(int opened, int closed) => closed == 0 ? 0 : ((double)opened / closed).RoundToHundredth();

    private static HorizontalBar[] MostCommon(IEnumerable<string> names, string color) =>
        [.. names.GroupBy(static name => name).LargestFirst().Take(4).Select(group => new HorizontalBar(group.Key, group.Count(), $"{group.Count()}", color))];

    private static IEnumerable<HorizontalBar> Median(string name, string color, IEnumerable<TimeSpan> times)
    {
        TimeSpan[] ordered = [.. times.Order()];
        if (ordered is [])
        {
            return [];
        }

        var median = ordered[ordered.Length / 2];
        return [new(name, median.TotalSeconds, Format(median), color)];
    }

    private static string Format(TimeSpan duration)
    {
        var minutes = (int)Math.Round(duration.TotalMinutes, MidpointRounding.AwayFromZero);
        return minutes switch
        {
            < 60 => $"{minutes}m",
            < 1440 => $"{minutes / 60}h {minutes % 60}m",
            _ => $"{minutes / 1440}d {minutes % 1440 / 60}h",
        };
    }

    private HorizontalBar[] MeasureTimeToMerge(IEnumerable<Issue> pullRequests)
    {
        var merged = pullRequests
            .Where(issue => issue.PullRequest is { MergedAt: { } mergedAt } && Age(mergedAt) < 30)
            .ToLookup(static issue => issue.User.IsBot, static issue => issue.PullRequest!.MergedAt!.Value - issue.CreatedAt);
        return [.. Median("People", "#8250df", merged[false]), .. Median("Bots", Shapes.BotColor, merged[true])];
    }

    private IEnumerable<Contribution> Opened(IEnumerable<Issue> issues) => issues.Select(issue => new Contribution(issue.User, Age(issue.CreatedAt)));

    private IEnumerable<Contribution> Closed(IEnumerable<Issue> issues) =>
        issues.Where(static issue => issue.ClosedAt is not null).Select(issue => new Contribution(issue.User, Age(issue.ClosedAt!.Value)));

    private int Age(DateTimeOffset time) => (int)Math.Floor((now - time).TotalDays);
}
