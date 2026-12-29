using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the activity of a repository in the last 30 days as an SVG panel.</summary>
/// <param name="statistics">The numbers to show.</param>
/// <param name="avatars">The pictures of the top committers by login, as data URIs.</param>
public sealed class ActivityPanel(ActivityStatistics statistics, IReadOnlyDictionary<string, string> avatars)
{
    private const double _left = 0.5;
    private const double _middle = 274.5;
    private const double _right = 547.5;

    private const double _contributionsTop = 0.5;
    private const double _comparisonsTop = 58;
    private const double _dailyTop = 138;
    private const double _barsTop = 268.5;
    private const double _contributorsTop = 388.5;
    private const double _botsTop = 446.5;
    private const double _coverageTop = 504.5;

    private const double _wideTitleX = 11.5;
    private const double _daysBottom = 119;

    private static readonly Color _issueColor = new("#4078c0");
    private static readonly Color _openedIssueColor = new("#54aeff");
    private static readonly Color _pullRequestColor = Palette.Purple;
    private static readonly Color _openedPullRequestColor = new("#d65cff");
    private static readonly Color _pushColor = new("#d1453b");
    private static readonly Color _peopleColor = new("#3f7d3a");
    private static readonly Color _pink = new("#e5399b");
    private static readonly Color _orange = new("#ff7b39");

    private readonly ActivityStatistics _statistics = statistics;
    private readonly IReadOnlyDictionary<string, string> _avatars = avatars;

    /// <param name="coverageChart">The code coverage of the last 30 days.</param>
    public XElement Draw(XElement coverageChart) =>
        Svg.Image(new(814, 665), "Repository activity in the last 30 days", [("font-family", "sans-serif"), ("font-weight", 600)],
            DrawContributions(),
            DrawComparison(_statistics.Issues.Ratio, _left, "Opened/Closed Issue Ratio", _issueColor),
            DrawComparison(_statistics.PullRequests.Opened.Comparison, _middle, "Pull Requests Opened", _pullRequestColor),
            DrawComparison(_statistics.Pushes.Comparison, _right, "Pushes", _pushColor),
            DrawOpenedAndClosed(_left, "Issues", _statistics.Issues, _openedIssueColor, _issueColor),
            DrawOpenedAndClosed(_middle, "Pull Requests", _statistics.PullRequests, _openedPullRequestColor, _pullRequestColor),
            DrawPushes(),
            DrawCommitters(),
            DrawIssueTypes(),
            DrawTimeToMerge(),
            DrawAccounts(_statistics.MostActive.People, _contributorsTop, "Top Contributors", _peopleColor, Palette.Green),
            DrawAccounts(_statistics.MostActive.Bots, _botsTop, "Bots", Palette.Text, Palette.Bots),
            DrawCoverage(coverageChart));

    private IEnumerable<XElement> DrawContributions()
    {
        var card = WideCard(_contributionsTop, 48);
        return card.Draw($"{_statistics.Contributions.Total} Contributions in the Last 30 Days", new(_wideTitleX, 29.5), _pink,
            card.DrawHeatmap(_statistics.Contributions.All, new(529.5, 19.5), 9, _pink));
    }

    private static IEnumerable<XElement> DrawComparison(Comparison comparison, double x, string title, Color color)
    {
        var (sign, arrow, trendColor) = comparison.Change switch
        {
            > 0 => ("+", "↑ ", Palette.Green),
            < 0 => ("", "↓ ", Palette.Red),
            _ => ("", "", Palette.Text),
        };
        var percent = comparison.ChangeInPercent is { } value ? $" ({value}%)" : "";
        var card = NarrowCard(new(x, _comparisonsTop), 70);
        return card.Draw($"{comparison.Current} {title}", new(10, 24), color,
            card.DrawText($"{sign}{comparison.Change}{percent}", new(10, 55), 12, Palette.Text),
            card.DrawTextAtRight($"{arrow}vs previous 30 days", new(10, 55), 12, trendColor));
    }

    private static IEnumerable<XElement> DrawOpenedAndClosed(double x, string title, OpenedAndClosed activity, Color openedColor, Color closedColor)
    {
        var (opened, closed) = activity;
        var card = CreateDailyCard(x, Math.Max(opened.All.Max(), closed.All.Max()));
        return card.Draw(title, closedColor, [($"Opened {opened.Total}", openedColor), ($"Closed {closed.Total}", closedColor), ("Bots", Palette.Bots)],
            [.. card.DrawDays(opened, new(13, _daysBottom), 4, openedColor), .. card.DrawDays(closed, new(17, _daysBottom), 3, closedColor)]);
    }

    private IEnumerable<XElement> DrawPushes()
    {
        var pushes = _statistics.Pushes;
        var card = CreateDailyCard(_right, pushes.All.Max());
        return card.Draw("Pushes", _pushColor, [($"People {pushes.People.Sum()}", _orange), ($"Bots {pushes.Bots.Sum()}", Palette.Bots)],
            card.DrawDays(pushes, new(13, _daysBottom), 7, _orange));
    }

    private IEnumerable<XElement> DrawCommitters() =>
        new BarsCard(BottomCard(_left), nameX: 28, barX: 112).Draw("Top Committers", _peopleColor, _statistics.TopCommitters.Select(committer => new HorizontalBar(committer.Login, committer.Commits, $"{committer.Commits}", Palette.Green, _avatars.GetValueOrDefault(committer.Login))));

    private IEnumerable<XElement> DrawIssueTypes() =>
        new BarsCard(BottomCard(_middle)).Draw("Open Issues by Type", _issueColor, _statistics.TopIssueTypes.Select(static type => new HorizontalBar(type.Name, type.Count, $"{type.Count}", _issueColor)));

    private IEnumerable<XElement> DrawTimeToMerge()
    {
        return new BarsCard(BottomCard(_right)).Draw("Median Time to Merge", _pullRequestColor,
            [.. TimeBar("People", _statistics.TimeToMerge.People, _pullRequestColor), .. TimeBar("Bots", _statistics.TimeToMerge.Bots, Palette.Bots)]);

        static IEnumerable<HorizontalBar> TimeBar(string name, TimeSpan? time, Color color) =>
            time is { } value ? [new(name, value.TotalSeconds, value.Format(), color)] : [];
    }

    /// <summary>Draws the last 30 days of accounts in two rows of 15 days.</summary>
    private static IEnumerable<XElement> DrawAccounts(IEnumerable<AccountActivity> accounts, double y, string title, Color color, Color heatmapColor)
    {
        const int half = MonthlyActivity.Days / 2;
        const double accountWidth = 130;
        const int rowHeight = 7;
        var card = WideCard(y, 48);
        return card.Draw(title, new(_wideTitleX, 29), color,
            accounts.SelectMany((account, index) => DrawAccount(account, 159.5 + (index * accountWidth))));

        IEnumerable<XElement> DrawAccount(AccountActivity account, double x) =>
        [
            card.DrawText(account.Login, new(x, 18), 11, color),
            .. card.DrawHeatmap(account.Days.Take(half), new(x, 24), rowHeight, heatmapColor),
            .. card.DrawHeatmap(account.Days.Skip(half), new(x, 24 + rowHeight), rowHeight, heatmapColor),
        ];
    }

    private static IEnumerable<XElement> DrawCoverage(XElement chart)
    {
        var card = WideCard(_coverageTop, 160);
        return card.Draw("Code Coverage in the Last 30 Days", new(_wideTitleX, 23.5), _peopleColor,
            card.DrawImage(chart, new(4.5, 32.5)));
    }

    private static Card WideCard(double y, double height) => new(new(_left, y), new(813, height));

    private static DailyCard CreateDailyCard(double x, int max) => new(NarrowCard(new(x, _dailyTop), 120), max);

    private static Card BottomCard(double x) => NarrowCard(new(x, _barsTop), 110);

    private static Card NarrowCard(Position corner, double height) => new(corner, new(266, height));
}

file static class Extensions
{
    extension(TimeSpan duration)
    {
        public string Format()
        {
            var rounded = TimeSpan.FromMinutes(Math.Round(duration.TotalMinutes, MidpointRounding.AwayFromZero));
            return rounded switch
            {
                { TotalHours: < 1 } => $"{rounded.Minutes}m",
                { TotalDays: < 1 } => $"{rounded.Hours}h {rounded.Minutes}m",
                _ => $"{rounded.Days}d {rounded.Hours}h",
            };
        }
    }
}
