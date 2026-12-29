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

    private const string _issueColor = "#4078c0";
    private const string _pullRequestColor = Palette.Purple;
    private const string _pushColor = "#d1453b";
    private const string _peopleColor = "#3f7d3a";
    private const string _botColor = Palette.Gray;
    private const string _pink = "#e5399b";
    private const string _orange = "#ff7b39";

    /// <param name="coverageChart">The code coverage of the last 30 days.</param>
    public XElement Draw(XElement coverageChart) =>
        Svg.Image(814, 665, "Repository activity in the last 30 days", [("font-family", "sans-serif"), ("font-weight", 600)],
            DrawContributions(),
            DrawComparison(_left, "Opened/Closed Issue Ratio", _issueColor, statistics.Issues.Ratio, statistics.Issues.RatioBefore),
            DrawComparison(_middle, "Pull Requests Opened", _pullRequestColor, statistics.PullRequests.Opened.Total, statistics.PullRequests.Opened.TotalBefore),
            DrawComparison(_right, "Pushes", _pushColor, statistics.Pushes.Total, statistics.Pushes.TotalBefore),
            DrawOpenedAndClosed(_left, "Issues", statistics.Issues, "#54aeff", _issueColor),
            DrawOpenedAndClosed(_middle, "Pull Requests", statistics.PullRequests, "#d65cff", _pullRequestColor),
            DrawPushes(),
            DrawCommitters(),
            DrawIssueTypes(),
            DrawTimeToMerge(),
            DrawAccounts(388.5, "Top Contributors", _peopleColor, Palette.Green, statistics.MostActive.People),
            DrawAccounts(446.5, "Bots", Palette.Text, _botColor, statistics.MostActive.Bots),
            DrawCoverage(coverageChart));

    private IEnumerable<XElement> DrawContributions()
    {
        var card = WideCard(0.5, 48);
        return card.Draw($"{statistics.Contributions.Total} Contributions in the Last 30 Days", 29.5, _pink,
            card.DrawHeatmap(statistics.Contributions.All, 529.5, 19.5, 9, _pink));
    }

    private static IEnumerable<XElement> DrawComparison(double x, string title, string color, double current, double before)
    {
        var change = (current - before).RoundToHundredth();
        var (sign, arrow, trendColor) = change switch
        {
            > 0 => ("+", "↑ ", Palette.Green),
            < 0 => ("", "↓ ", Palette.Red),
            _ => ("", "", Palette.Text),
        };
        var percent = before == 0 ? "" : $" ({Math.Round(change / before * 100, MidpointRounding.AwayFromZero)}%)";
        var card = NarrowCard(x, 58, 70);
        return card.Draw($"{current} {title}", 24, color,
            card.DrawText($"{sign}{change}{percent}", 10, 55, 12, Palette.Text),
            card.DrawTextAtRight($"{arrow}vs previous 30 days", 55, 12, trendColor));
    }

    private static IEnumerable<XElement> DrawOpenedAndClosed(double x, string title, OpenedAndClosed activity, string openedColor, string closedColor)
    {
        var (opened, closed) = activity;
        var card = CreateDailyCard(x, Math.Max(opened.All.Max(), closed.All.Max()));
        return card.Draw(title, closedColor, [($"Opened {opened.Total}", openedColor), ($"Closed {closed.Total}", closedColor), ("Bots", _botColor)],
            [.. card.DrawDays(opened, 13, 4, openedColor), .. card.DrawDays(closed, 17, 3, closedColor)]);
    }

    private IEnumerable<XElement> DrawPushes()
    {
        var pushes = statistics.Pushes;
        var card = CreateDailyCard(_right, pushes.All.Max());
        return card.Draw("Pushes", _pushColor, [($"People {pushes.People.Sum()}", _orange), ($"Bots {pushes.Bots.Sum()}", _botColor)],
            card.DrawDays(pushes, 13, 7, _orange));
    }

    private IEnumerable<XElement> DrawCommitters() =>
        new BarsCard(BottomCard(_left), nameX: 28, barX: 112).Draw("Top Committers", _peopleColor, statistics.TopCommitters.Select(committer => new HorizontalBar(committer.Login, committer.Commits, $"{committer.Commits}", Palette.Green, avatars.GetValueOrDefault(committer.Login))));

    private IEnumerable<XElement> DrawIssueTypes() =>
        new BarsCard(BottomCard(_middle)).Draw("Open Issues by Type", _issueColor, statistics.TopIssueTypes.Select(static type => new HorizontalBar(type.Name, type.Count, $"{type.Count}", _issueColor)));

    private IEnumerable<XElement> DrawTimeToMerge()
    {
        return new BarsCard(BottomCard(_right)).Draw("Median Time to Merge", _pullRequestColor,
            [.. TimeBar("People", statistics.TimeToMerge.People, _pullRequestColor), .. TimeBar("Bots", statistics.TimeToMerge.Bots, _botColor)]);

        static IEnumerable<HorizontalBar> TimeBar(string name, TimeSpan? time, string color) =>
            time is { } value ? [new(name, value.TotalSeconds, value.Format(), color)] : [];
    }

    /// <summary>Draws the last 30 days of accounts in two rows of 15 days.</summary>
    private static IEnumerable<XElement> DrawAccounts(double y, string title, string color, string heatmapColor, IEnumerable<AccountActivity> accounts)
    {
        const int half = MonthlyActivity.Days / 2;
        const int accountWidth = 130;
        const int rowHeight = 7;
        var card = WideCard(y, 48);
        return card.Draw(title, 29, color,
            accounts.SelectMany((account, index) => DrawAccount(account, 159.5 + (index * accountWidth))));

        IEnumerable<XElement> DrawAccount(AccountActivity account, double x) =>
        [
            card.DrawText(account.Login, x, 18, 11, color),
            .. card.DrawHeatmap(account.Days.Take(half), x, 24, rowHeight, heatmapColor),
            .. card.DrawHeatmap(account.Days.Skip(half), x, 24 + rowHeight, rowHeight, heatmapColor),
        ];
    }

    private static IEnumerable<XElement> DrawCoverage(XElement chart)
    {
        var card = WideCard(504.5, 160);
        return card.Draw("Code Coverage in the Last 30 Days", 23.5, _peopleColor,
            card.DrawImage(chart, 4.5, 32.5));
    }

    private static Card WideCard(double y, int height) => new(_left, y, 813, height, titleX: 11.5);

    private static Card NarrowCard(double x, double y, int height) => new(x, y, 266, height);

    private static DailyCard CreateDailyCard(double x, int max) => new(NarrowCard(x, 138, 120), max);

    private static Card BottomCard(double x) => NarrowCard(x, 268.5, 110);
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
