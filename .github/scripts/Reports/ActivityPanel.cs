using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the recent activity of a repository as an SVG panel.</summary>
/// <param name="statistics">The numbers to show.</param>
/// <param name="avatars">The pictures of the contributors by login, as data URIs.</param>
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

    private const double _contributionsHeight = 96;
    private const double _comparisonHeight = 70;
    private const double _dailyHeight = 120;
    private const double _barsHeight = BarsCard.HeaderHeight + (ActivityStatistics.TopNames * BarsCard.RowHeight);
    private const double _contributorsHeight = 132;
    private const double _coverageHeight = _chartTop + CoverageChart.Height + 7.5;

    private const double _contributionsTop = _border;
    private const double _comparisonsTop = _contributionsTop + _contributionsHeight + _rowGap;
    private const double _dailyTop = _comparisonsTop + _comparisonHeight + _rowGap;
    private const double _barsTop = _dailyTop + _dailyHeight + _rowGap;
    private const double _contributorsTop = _barsTop + _barsHeight + _rowGap;
    private const double _coverageTop = _contributorsTop + _contributorsHeight + _rowGap;

    private const double _wideTitleX = 11.5;
    private const double _chartLeft = 4.5;
    private const double _chartTop = 32.5;
    private const double _calendarTop = 24.5;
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
        Svg.Create(new(_left + _wideWidth + _border, _coverageTop + _coverageHeight + _border), "Repository activity",
            DrawContributions(),
            DrawComparison(_statistics.Issues.Ratio, _left, "Opened/Closed Issue Ratio", _issueColor),
            DrawComparison(_statistics.PullRequests.Opened.Comparison, _middle, "Pull Requests Opened", _pullRequestColor),
            DrawComparison(_statistics.Pushes.Comparison, _right, "Pushes", _pushColor),
            DrawOpenedAndClosed(_left, "Issues", _statistics.Issues, _openedIssueColor, _issueColor),
            DrawOpenedAndClosed(_middle, "Pull Requests", _statistics.PullRequests, _openedPullRequestColor, _pullRequestColor),
            DrawPushes(),
            DrawOpenIssueTypes(),
            DrawClosedIssueTypes(),
            DrawMergedAreas(),
            DrawContributors(),
            DrawCoverage(coverageChart)).SansSerif().FontWeight(600);

    private IEnumerable<XElement> DrawContributions()
    {
        const double calendarX = _wideWidth - Card.CalendarWidth - 14.5;
        var calendar = _statistics.Contributions;
        var corner = new Position(calendarX, _calendarTop);
        var card = WideCard(_contributionsTop, _contributionsHeight);
        return DrawLast3Months(card, $"{calendar.Total} Contributions", _pink,
        [
            .. card.DrawMonths(calendar, new(calendarX + 2, 17)),
            .. card.DrawCalendar(calendar, corner),
            .. card.DrawMonthLines(calendar, corner, top: 9.5),
        ]);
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

    private IEnumerable<XElement> DrawOpenIssueTypes() =>
        new BarsCard(BottomCard(_left)).Draw("Open Issues by Type", _issueColor, _statistics.OpenIssueTypes);

    private IEnumerable<XElement> DrawClosedIssueTypes()
    {
        var card = BottomCard(_middle);
        return DrawLast30Days(card, new BarsCard(card).Draw("Closed Issues by Type", _issueColor, _statistics.ClosedIssueTypes));
    }

    private IEnumerable<XElement> DrawMergedAreas()
    {
        var card = BottomCard(_right);
        return DrawLast30Days(card, new BarsCard(card, barX: 100).Draw("Merged PRs by Area", _pullRequestColor, _statistics.MergedAreas));
    }

    private static IEnumerable<XElement> DrawLast30Days(Card card, IEnumerable<XElement> content) =>
        content.Append(card.DrawTextAtRight($"{MonthlyActivity.Days} days", new(10, 23.5), 11, Palette.Text));

    private IEnumerable<XElement> DrawContributors()
    {
        const double accountsLeft = 159.5;
        const double timeToMergeY = 120;
        const double accountWidth = (_wideWidth - accountsLeft - 4.5) / ActivityStatistics.TopAccounts;
        var card = WideCard(_contributorsTop, _contributorsHeight);
        return DrawLast3Months(card, "Contributors", _peopleColor,
        [
            card.DrawText("Median time to merge", new(_wideTitleX, timeToMergeY), 11, Palette.Text),
            .. _statistics.Contributors.SelectMany((account, index) => DrawContributor(account, accountsLeft + (index * accountWidth))),
        ]);

        IEnumerable<XElement> DrawContributor(AccountActivity account, double x)
        {
            var ((login, _, commits), contributions, timeToMerge) = account;
            var corner = new Position(x, _calendarTop);
            return
            [
                card.DrawBar(corner with { Y = 8.5 }, new(8, 8), Palette.GetAccountColor(login)),
                .. DrawPicture(login, new(x + 12, 5.5)),
                card.DrawText(login, new(x + 30, 17), 11, Palette.Text),
                .. card.DrawCalendar(contributions, corner),
                .. card.DrawMonthLines(contributions, corner, top: corner.Y),
                card.DrawText($"{commits} commits", new(x, 104), 11, Palette.Text),
                card.DrawText(timeToMerge?.Format() ?? "–", new(x, timeToMergeY), 11, Palette.Text),
            ];
        }

        IEnumerable<XElement> DrawPicture(string login, Position position)
        {
            if (_avatars.TryGetValue(login, out var picture))
            {
                yield return card.DrawRoundPicture(picture, position, 14);
            }
        }
    }

    private static IEnumerable<XElement> DrawLast3Months(Card card, string title, Color color, IEnumerable<XElement> content) =>
        card.Draw(title, new(_wideTitleX, 29.5), color,
        [
            card.DrawText($"in the last {ContributionCalendar.Months} months", new(_wideTitleX, 47.5), 12, Palette.Text),
            .. content,
        ]);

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
