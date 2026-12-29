using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the activity of a repository in the last 30 days as an SVG panel.</summary>
public static class ActivityPanel
{
    private const int FullWidth = 813;
    private const int CardWidth = 266;
    private const double Left = 0.5;
    private const double Middle = 274.5;
    private const double Right = 547.5;

    private const string IssueColor = "#4078c0";
    private const string PullRequestColor = Palette.Purple;
    private const string PushColor = "#d1453b";
    private const string PeopleColor = "#3f7d3a";
    private const string BotColor = Palette.Gray;
    private const string Pink = "#e5399b";
    private const string Orange = "#ff7b39";

    /// <param name="statistics">The numbers to show.</param>
    /// <param name="avatars">The pictures of the top committers by login, as data URIs.</param>
    /// <param name="coverageChart">The code coverage of the last 30 days.</param>
    public static XElement Draw(ActivityStatistics statistics, IReadOnlyDictionary<string, string> avatars, XElement coverageChart) =>
        Svg.Image(814, 665, "Repository activity in the last 30 days", [("font-family", "sans-serif"), ("font-weight", 600)],
            DrawContributions(statistics.Contributions),
            DrawComparison(Left, "Opened/Closed Issue Ratio", IssueColor, statistics.Issues.Ratio, statistics.Issues.RatioBefore),
            DrawComparison(Middle, "Pull Requests Opened", PullRequestColor, statistics.PullRequests.Opened.Total, statistics.PullRequests.Opened.TotalBefore),
            DrawComparison(Right, "Pushes", PushColor, statistics.Pushes.Total, statistics.Pushes.TotalBefore),
            DrawOpenedAndClosed(Left, "Issues", statistics.Issues, "#54aeff", IssueColor),
            DrawOpenedAndClosed(Middle, "Pull Requests", statistics.PullRequests, "#d65cff", PullRequestColor),
            DrawPushes(Right, statistics.Pushes),
            DrawCommitters(Left, statistics.TopCommitters, avatars),
            DrawBars(Middle, "Open Issues by Type", IssueColor, [.. statistics.TopIssueTypes.Select(static type => new HorizontalBar(type.Name, type.Count, $"{type.Count}", IssueColor))]),
            DrawTimeToMerge(Right, statistics.TimeToMergeOfPeople, statistics.TimeToMergeOfBots),
            DrawAccounts(388.5, "Top Contributors", PeopleColor, Palette.Green, statistics.TopPeople),
            DrawAccounts(446.5, "Bots", Palette.Text, BotColor, statistics.TopBots),
            DrawCoverage(coverageChart));

    private static IEnumerable<XElement> DrawContributions(MonthlyActivity contributions) =>
    [
        Shapes.Box(Left, 0.5, FullWidth, 48),
        Shapes.Text($"{contributions.Total} Contributions in the Last 30 Days", 12, 30, 14, Pink),
        .. Shapes.Heatmap(contributions.All, 530, 20, 9, Pink),
    ];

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
        return
        [
            Shapes.Box(x, 58, CardWidth, 70),
            Shapes.Text($"{current} {title}", x + 10, 82, 14, color),
            Shapes.Text($"{sign}{change}{percent}", x + 10, 113, 12, Palette.Text),
            Shapes.TextToLeft($"{arrow}vs previous 30 days", x + 256, 113, 12, trendColor),
        ];
    }

    private static IEnumerable<XElement> DrawOpenedAndClosed(double x, string title, OpenedAndClosed activity, string openedColor, string closedColor)
    {
        var (opened, closed) = activity;
        var max = Math.Max(opened.All.Max(), closed.All.Max());
        return
        [
            .. DrawDailyCard(x, title, closedColor, ($"Opened {opened.Total}", openedColor), ($"Closed {closed.Total}", closedColor), ("Bots", BotColor)),
            .. DrawDays(opened, x + 13, 4, max, openedColor),
            .. DrawDays(closed, x + 17, 3, max, closedColor),
        ];
    }

    private static IEnumerable<XElement> DrawPushes(double x, MonthlyActivity pushes) =>
    [
        .. DrawDailyCard(x, "Pushes", PushColor, ($"People {pushes.People.Sum()}", Orange), ($"Bots {pushes.Bots.Sum()}", BotColor)),
        .. DrawDays(pushes, x + 13, 7, pushes.All.Max(), Orange),
    ];

    private static IEnumerable<XElement> DrawDailyCard(double x, string title, string color, params IEnumerable<(string Name, string Color)> legend) =>
    [
        Shapes.Box(x, 138, CardWidth, 120),
        Shapes.Text(title, x + 10, 162, 14, color),
        .. legend.Select((item, index) => Shapes.TextToLeft($"● {item.Name}", x + 256, 154 + (index * 14), 11, item.Color)),
    ];

    /// <summary>Draws a bar for each day, with bots stacked on top of people.</summary>
    private static IEnumerable<XElement> DrawDays(MonthlyActivity activity, double x, int width, int max, string color)
    {
        const int bottom = 257;
        const int maxHeight = 72;
        const int step = 8;
        for (var day = 0; day < MonthlyActivity.Days; day++, x += step)
        {
            var people = (double)activity.People[day] / max * maxHeight;
            var bots = (double)activity.Bots[day] / max * maxHeight;
            if (people > 0)
            {
                yield return Shapes.Bar(x, bottom - people, width, people, color);
            }

            if (bots > 0)
            {
                yield return Shapes.Bar(x, bottom - people - bots, width, bots, BotColor);
            }
        }
    }

    private static IEnumerable<XElement> DrawCommitters(double x, IReadOnlyList<Committer> committers, IReadOnlyDictionary<string, string> avatars) =>
    [
        .. DrawBars(x, "Top Committers", PeopleColor, [.. committers.Select(static committer => new HorizontalBar(committer.Login, committer.Commits, $"{committer.Commits}", Palette.Green))], nameX: 28, barX: 112),
        .. from row in committers.Index()
           where avatars.ContainsKey(row.Item.Login)
           select Shapes.RoundPicture(avatars[row.Item.Login], x + 10, RowY(row.Index) - 11, 14),
    ];

    private static IEnumerable<XElement> DrawTimeToMerge(double x, TimeSpan? people, TimeSpan? bots)
    {
        return DrawBars(x, "Median Time to Merge", PullRequestColor, [.. TimeBar("People", people, PullRequestColor), .. TimeBar("Bots", bots, BotColor)]);

        static IEnumerable<HorizontalBar> TimeBar(string name, TimeSpan? time, string color) =>
            time is { } value ? [new(name, value.TotalSeconds, Format(value), color)] : [];
    }

    private static IEnumerable<XElement> DrawBars(double x, string title, string color, IReadOnlyCollection<HorizontalBar> bars, int nameX = 10, int barX = 74)
    {
        var width = 198 - barX;
        var max = bars.Select(static bar => bar.Value).DefaultIfEmpty().Max();
        return
        [
            Shapes.Box(x, 268.5, CardWidth, 110),
            Shapes.Text(title, x + 10, 292, 14, color),
            .. bars.SelectMany((bar, index) => DrawRow(bar, RowY(index))),
        ];

        IEnumerable<XElement> DrawRow(HorizontalBar bar, int y) =>
        [
            Shapes.Text(bar.Name, x + nameX, y, 11, Palette.Text),
            Shapes.Bar(x + barX, y - 8, width, 8, bar.Color, 0.15),
            Shapes.Bar(x + barX, y - 8, bar.Value / max * width, 8, bar.Color),
            Shapes.TextToLeft(bar.Label, x + 256, y, 11, Palette.Text),
        ];
    }

    private static int RowY(int index) => 312 + (index * 17);

    /// <summary>Draws the last 30 days of accounts in two rows of 15 days.</summary>
    private static IEnumerable<XElement> DrawAccounts(double y, string title, string color, string heatmapColor, IEnumerable<AccountActivity> accounts)
    {
        const int half = MonthlyActivity.Days / 2;
        return
        [
            Shapes.Box(Left, y, FullWidth, 48),
            Shapes.Text(title, 12, y + 29, 14, color),
            .. accounts.SelectMany((account, index) => DrawAccount(account, 160 + (index * 130))),
        ];

        IEnumerable<XElement> DrawAccount(AccountActivity account, int x) =>
        [
            Shapes.Text(account.Login, x, y + 18, 11, color),
            .. Shapes.Heatmap(account.Days.Take(half), x, y + 24, 7, heatmapColor),
            .. Shapes.Heatmap(account.Days.Skip(half), x, y + 31, 7, heatmapColor),
        ];
    }

    private static IEnumerable<XElement> DrawCoverage(XElement chart) =>
    [
        Shapes.Box(Left, 504.5, FullWidth, 160),
        Shapes.Text("Code Coverage in the Last 30 Days", 12, 528, 14, PeopleColor),
        Svg.Element("g", [("transform", "translate(5 537)")], chart),
    ];

    private static string Format(TimeSpan duration)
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
