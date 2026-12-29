using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the activity of a repository in the last 30 days as an SVG panel.</summary>
/// <param name="statistics">The numbers to show.</param>
/// <param name="avatars">The pictures of the top committers by login, as data URIs.</param>
public sealed class ActivityPanel(ActivityStatistics statistics, IReadOnlyDictionary<string, string> avatars)
{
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

    /// <param name="coverageChart">The code coverage of the last 30 days.</param>
    public XElement Draw(XElement coverageChart) =>
        Svg.Image(814, 665, "Repository activity in the last 30 days", [("font-family", "sans-serif"), ("font-weight", 600)],
            DrawContributions(),
            DrawComparison(Left, "Opened/Closed Issue Ratio", IssueColor, statistics.Issues.Ratio, statistics.Issues.RatioBefore),
            DrawComparison(Middle, "Pull Requests Opened", PullRequestColor, statistics.PullRequests.Opened.Total, statistics.PullRequests.Opened.TotalBefore),
            DrawComparison(Right, "Pushes", PushColor, statistics.Pushes.Total, statistics.Pushes.TotalBefore),
            DrawOpenedAndClosed(Left, "Issues", statistics.Issues, "#54aeff", IssueColor),
            DrawOpenedAndClosed(Middle, "Pull Requests", statistics.PullRequests, "#d65cff", PullRequestColor),
            DrawPushes(),
            DrawCommitters(),
            DrawIssueTypes(),
            DrawTimeToMerge(),
            DrawAccounts(388.5, "Top Contributors", PeopleColor, Palette.Green, statistics.TopPeople),
            DrawAccounts(446.5, "Bots", Palette.Text, BotColor, statistics.TopBots),
            DrawCoverage(coverageChart));

    private IEnumerable<XElement> DrawContributions()
    {
        var card = WideCard(0.5, 48);
        return
        [
            card.DrawBorder(),
            card.DrawTitle($"{statistics.Contributions.Total} Contributions in the Last 30 Days", 29.5, Pink),
            .. card.DrawHeatmap(statistics.Contributions.All, 529.5, 19.5, 9, Pink),
        ];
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
        return
        [
            card.DrawBorder(),
            card.DrawTitle($"{current} {title}", 24, color),
            card.DrawText($"{sign}{change}{percent}", 10, 55, 12, Palette.Text),
            card.DrawTextAtRight($"{arrow}vs previous 30 days", 55, 12, trendColor),
        ];
    }

    private static IEnumerable<XElement> DrawOpenedAndClosed(double x, string title, OpenedAndClosed activity, string openedColor, string closedColor)
    {
        var (opened, closed) = activity;
        var max = Math.Max(opened.All.Max(), closed.All.Max());
        var card = DailyCard(x);
        return
        [
            .. DrawLegend(card, title, closedColor, ($"Opened {opened.Total}", openedColor), ($"Closed {closed.Total}", closedColor), ("Bots", BotColor)),
            .. DrawDays(card, opened, 13, 4, max, openedColor),
            .. DrawDays(card, closed, 17, 3, max, closedColor),
        ];
    }

    private IEnumerable<XElement> DrawPushes()
    {
        var pushes = statistics.Pushes;
        var card = DailyCard(Right);
        return
        [
            .. DrawLegend(card, "Pushes", PushColor, ($"People {pushes.People.Sum()}", Orange), ($"Bots {pushes.Bots.Sum()}", BotColor)),
            .. DrawDays(card, pushes, 13, 7, pushes.All.Max(), Orange),
        ];
    }

    private static IEnumerable<XElement> DrawLegend(Card card, string title, string color, params IEnumerable<(string Name, string Color)> legend) =>
    [
        card.DrawBorder(),
        card.DrawTitle(title, 24, color),
        .. legend.Select((item, index) => card.DrawTextAtRight($"● {item.Name}", 16 + (index * 14), 11, item.Color)),
    ];

    /// <summary>Draws a bar for each day, with bots stacked on top of people.</summary>
    private static IEnumerable<XElement> DrawDays(Card card, MonthlyActivity activity, int x, int width, int max, string color)
    {
        const int bottom = 119;
        const int maxHeight = 72;
        const int step = 8;
        for (var day = 0; day < MonthlyActivity.Days; day++, x += step)
        {
            var people = (double)activity.People[day] / max * maxHeight;
            var bots = (double)activity.Bots[day] / max * maxHeight;
            if (people > 0)
            {
                yield return card.DrawBar(x, bottom - people, width, people, color);
            }

            if (bots > 0)
            {
                yield return card.DrawBar(x, bottom - people - bots, width, bots, BotColor);
            }
        }
    }

    private IEnumerable<XElement> DrawCommitters()
    {
        var card = BarsCard(Left);
        var committers = statistics.TopCommitters;
        return
        [
            .. DrawBars(card, "Top Committers", PeopleColor, committers.Select(static committer => new HorizontalBar(committer.Login, committer.Commits, $"{committer.Commits}", Palette.Green)), nameX: 28, barX: 112),
            .. from row in committers.Index()
               where avatars.ContainsKey(row.Item.Login)
               select card.DrawRoundPicture(avatars[row.Item.Login], 10, RowY(row.Index) - 11, 14),
        ];
    }

    private IEnumerable<XElement> DrawIssueTypes() =>
        DrawBars(BarsCard(Middle), "Open Issues by Type", IssueColor, statistics.TopIssueTypes.Select(static type => new HorizontalBar(type.Name, type.Count, $"{type.Count}", IssueColor)));

    private IEnumerable<XElement> DrawTimeToMerge()
    {
        return DrawBars(BarsCard(Right), "Median Time to Merge", PullRequestColor,
            [.. TimeBar("People", statistics.TimeToMergeOfPeople, PullRequestColor), .. TimeBar("Bots", statistics.TimeToMergeOfBots, BotColor)]);

        static IEnumerable<HorizontalBar> TimeBar(string name, TimeSpan? time, string color) =>
            time is { } value ? [new(name, value.TotalSeconds, Format(value), color)] : [];
    }

    private static IEnumerable<XElement> DrawBars(Card card, string title, string color, IEnumerable<HorizontalBar> bars, int nameX = 10, int barX = 74)
    {
        var width = 198 - barX;
        HorizontalBar[] rows = [.. bars];
        var max = rows.Select(static bar => bar.Value).DefaultIfEmpty().Max();
        return
        [
            card.DrawBorder(),
            card.DrawTitle(title, 23.5, color),
            .. rows.SelectMany((bar, index) => DrawRow(bar, RowY(index))),
        ];

        IEnumerable<XElement> DrawRow(HorizontalBar bar, double y) =>
        [
            card.DrawText(bar.Name, nameX, y, 11, Palette.Text),
            card.DrawBar(barX, y - 8, width, 8, bar.Color, 0.15),
            card.DrawBar(barX, y - 8, bar.Value / max * width, 8, bar.Color),
            card.DrawTextAtRight(bar.Label, y, 11, Palette.Text),
        ];
    }

    private static double RowY(int index) => 43.5 + (index * 17);

    /// <summary>Draws the last 30 days of accounts in two rows of 15 days.</summary>
    private static IEnumerable<XElement> DrawAccounts(double y, string title, string color, string heatmapColor, IEnumerable<AccountActivity> accounts)
    {
        const int half = MonthlyActivity.Days / 2;
        var card = WideCard(y, 48);
        return
        [
            card.DrawBorder(),
            card.DrawTitle(title, 29, color),
            .. accounts.SelectMany((account, index) => DrawAccount(account, 159.5 + (index * 130))),
        ];

        IEnumerable<XElement> DrawAccount(AccountActivity account, double x) =>
        [
            card.DrawText(account.Login, x, 18, 11, color),
            .. card.DrawHeatmap(account.Days.Take(half), x, 24, 7, heatmapColor),
            .. card.DrawHeatmap(account.Days.Skip(half), x, 31, 7, heatmapColor),
        ];
    }

    private static IEnumerable<XElement> DrawCoverage(XElement chart)
    {
        var card = WideCard(504.5, 160);
        return
        [
            card.DrawBorder(),
            card.DrawTitle("Code Coverage in the Last 30 Days", 23.5, PeopleColor),
            card.DrawImage(chart, 4.5, 32.5),
        ];
    }

    private static Card WideCard(double y, int height) => new(Left, y, 813, height, titleX: 11.5);

    private static Card NarrowCard(double x, double y, int height) => new(x, y, 266, height);

    private static Card DailyCard(double x) => NarrowCard(x, 138, 120);

    private static Card BarsCard(double x) => NarrowCard(x, 268.5, 110);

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
