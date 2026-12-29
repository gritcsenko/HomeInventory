using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the activity of a repository in the last 30 days as an SVG panel.</summary>
/// <param name="statistics">The numbers to show.</param>
/// <param name="avatars">The pictures of the top committers by login, as data URIs.</param>
public sealed class ActivityPanel(ActivityStatistics statistics, IReadOnlyDictionary<string, string> avatars)
{
    /// <summary>The width that the coverage chart has on its card.</summary>
    public const double CoverageChartWidth = _wideWidth - _chartLeft - 10.5;

    // The middle of a border that is one pixel wide. It keeps the borders of the cards sharp.
    private const double _border = 0.5;
    private const double _columnGap = 8;
    private const double _rowGap = 10;

    private const double _narrowWidth = 266;
    private const double _left = _border;
    private const double _middle = _left + _narrowWidth + _columnGap;
    private const double _right = _middle + _narrowWidth + _columnGap;
    private const double _wideWidth = _right + _narrowWidth - _left;

    private const double _heatmapHeight = 48;
    private const double _comparisonHeight = 70;
    private const double _dailyHeight = 120;
    private const double _barsHeight = BarsCard.HeaderHeight + (ActivityStatistics.TopNames * BarsCard.RowHeight);
    private const double _coverageHeight = _chartTop + CoverageChart.Height + 7.5;

    private const double _contributionsTop = _border;
    private const double _comparisonsTop = _contributionsTop + _heatmapHeight + _rowGap;
    private const double _dailyTop = _comparisonsTop + _comparisonHeight + _rowGap;
    private const double _barsTop = _dailyTop + _dailyHeight + _rowGap;
    private const double _contributorsTop = _barsTop + _barsHeight + _rowGap;
    private const double _botsTop = _contributorsTop + _heatmapHeight + _rowGap;
    private const double _coverageTop = _botsTop + _heatmapHeight + _rowGap;

    private const double _wideTitleX = 11.5;
    private const double _chartLeft = 4.5;
    private const double _chartTop = 32.5;
    private const double _daysLeft = 13;
    private const double _daysBottom = _dailyHeight - 1;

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
        Svg.Image(new(_left + _wideWidth + _border, _coverageTop + _coverageHeight + _border), "Repository activity in the last 30 days", [("font-family", "sans-serif"), ("font-weight", 600)],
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
        const int dayWidth = 9;
        const double heatmapX = _wideWidth - (MonthlyActivity.Days * dayWidth) - 14.5;
        var card = WideCard(_contributionsTop, _heatmapHeight);
        return card.Draw($"{_statistics.Contributions.Total} Contributions in the Last 30 Days", new(_wideTitleX, 29.5), _pink,
            card.DrawHeatmap(_statistics.Contributions.All, new(heatmapX, 19.5), dayWidth, _pink));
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
        var card = NarrowCard(new(x, _comparisonsTop), _comparisonHeight);
        return card.Draw($"{comparison.Current} {title}", new(10, 24), color,
            card.DrawText($"{sign}{comparison.Change}{percent}", new(10, 55), 12, Palette.Text),
            card.DrawTextAtRight($"{arrow}vs previous 30 days", new(10, 55), 12, trendColor));
    }

    private static IEnumerable<XElement> DrawOpenedAndClosed(double x, string title, OpenedAndClosed activity, Color openedColor, Color closedColor)
    {
        const double openedWidth = 4;
        var (opened, closed) = activity;
        var card = CreateDailyCard(x, Math.Max(opened.All.Max(), closed.All.Max()));
        return card.Draw(title, closedColor, [($"Opened {opened.Total}", openedColor), ($"Closed {closed.Total}", closedColor), ("Bots", Palette.Bots)],
            [.. card.DrawDays(opened, new(_daysLeft, _daysBottom), openedWidth, openedColor), .. card.DrawDays(closed, new(_daysLeft + openedWidth, _daysBottom), DailyCard.BarWidth - openedWidth, closedColor)]);
    }

    private IEnumerable<XElement> DrawPushes()
    {
        var pushes = _statistics.Pushes;
        var card = CreateDailyCard(_right, pushes.All.Max());
        return card.Draw("Pushes", _pushColor, [($"People {pushes.People.Sum()}", _orange), ($"Bots {pushes.Bots.Sum()}", Palette.Bots)],
            card.DrawDays(pushes, new(_daysLeft, _daysBottom), DailyCard.BarWidth, _orange));
    }

    private IEnumerable<XElement> DrawCommitters() =>
        new BarsCard(BottomCard(_left), nameX: BarsCard.NameBesidePictureX, barX: 112).Draw("Top Committers", _peopleColor, _statistics.TopCommitters.Select(committer => new HorizontalBar(committer.Login, committer.Commits, $"{committer.Commits}", Palette.Green, _avatars.GetValueOrDefault(committer.Login))));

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
        const double accountsLeft = 159.5;
        const double accountWidth = (_wideWidth - accountsLeft - 4.5) / ActivityStatistics.TopAccounts;
        const int rowHeight = 7;
        var card = WideCard(y, _heatmapHeight);
        return card.Draw(title, new(_wideTitleX, 29), color,
            accounts.SelectMany((account, index) => DrawAccount(account, accountsLeft + (index * accountWidth))));

        IEnumerable<XElement> DrawAccount(AccountActivity account, double x) =>
        [
            card.DrawText(account.Login, new(x, 18), 11, color),
            .. card.DrawHeatmap(account.Days.Take(half), new(x, 24), rowHeight, heatmapColor),
            .. card.DrawHeatmap(account.Days.Skip(half), new(x, 24 + rowHeight), rowHeight, heatmapColor),
        ];
    }

    private static IEnumerable<XElement> DrawCoverage(XElement chart)
    {
        var card = WideCard(_coverageTop, _coverageHeight);
        return card.Draw("Code Coverage in the Last 30 Days", new(_wideTitleX, 23.5), _peopleColor,
            card.DrawImage(chart, new(_chartLeft, _chartTop)));
    }

    private static Card WideCard(double y, double height) => new(new(_left, y), new(_wideWidth, height));

    private static DailyCard CreateDailyCard(double x, int max) => new(NarrowCard(new(x, _dailyTop), _dailyHeight), max);

    private static Card BottomCard(double x) => NarrowCard(new(x, _barsTop), _barsHeight);

    private static Card NarrowCard(Position corner, double height) => new(corner, new(_narrowWidth, height));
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
