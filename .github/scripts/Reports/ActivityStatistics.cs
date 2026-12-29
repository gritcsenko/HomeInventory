namespace HomeInventory.Scripts.Reports;

/// <summary>The numbers of the activity panel.</summary>
public sealed record ActivityStatistics(
    MonthlyActivity Contributions,
    OpenedAndClosed Issues,
    OpenedAndClosed PullRequests,
    MonthlyActivity Pushes,
    IReadOnlyCollection<Committer> TopCommitters,
    IReadOnlyCollection<(string Name, int Count)> TopIssueTypes,
    PeopleAndBots<TimeSpan?> TimeToMerge,
    PeopleAndBots<IReadOnlyCollection<AccountActivity>> MostActive)
{
    private const int _topNames = 4;
    private const int _topAccounts = 5;

    public static ActivityStatistics Calculate(RepositoryActivity activity, DateTimeOffset now)
    {
        var monthAgo = now.AddDays(-MonthlyActivity.Days);
        var issues = activity.Issues.Where(static item => !item.IsPullRequest).AsReadOnly();
        var pullRequests = activity.Issues.Where(static item => item.IsPullRequest).AsReadOnly();
        var pushes = activity.Events.Where(static e => e.IsPush).Select(static e => new Contribution(e.Actor, e.Timestamp)).AsReadOnly();
        var contributions = activity.Issues.Opened().Concat(pushes).AsReadOnly();
        var active = contributions
            .Concat(activity.FindCommitsOfCodingAgents())
            .Where(contribution => contribution.Time > monthAgo)
            .ToLookup(static contribution => contribution.User.IsBot);
        var timesToMerge = pullRequests
            .Where(item => item.MergedAt > monthAgo)
            .ToLookup(static item => item.User.IsBot, static item => item.TimeToMerge);

        return new(
            Contributions: new(contributions, now),
            Issues: new(issues, now),
            PullRequests: new(pullRequests, now),
            Pushes: new(pushes, now),
            TopCommitters: activity.FindTopCommitters(_topNames),
            TopIssueTypes: activity.FindTopIssueTypes(_topNames),
            TimeToMerge: new(People: timesToMerge[false].Median(), Bots: timesToMerge[true].Median()),
            MostActive: new(People: active[false].FindMostActive(_topAccounts, now), Bots: active[true].FindMostActive(_topAccounts, now)));
    }
}

file static class Extensions
{
    extension(IEnumerable<Contribution> contributions)
    {
        public IReadOnlyCollection<AccountActivity> FindMostActive(int count, DateTimeOffset now) =>
        [
            .. contributions
                .GroupBy(static contribution => contribution.User.Login)
                .LargestFirst()
                .Take(count)
                .Select(group => new AccountActivity(group.Key, new MonthlyActivity(group, now).All)),
        ];
    }

    extension(IEnumerable<TimeSpan?> times)
    {
        public TimeSpan? Median() => FindMiddle([.. times.OfType<TimeSpan>().Order()]);
    }

    private static TimeSpan? FindMiddle(ReadOnlySpan<TimeSpan> ordered) =>
        ordered switch
        {
            [] => null,
            [var middle] => middle,
            [_, var upper] => upper,
            [_, .. var inner, _] => FindMiddle(inner),
        };
}
