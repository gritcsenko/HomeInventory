namespace HomeInventory.Scripts.Reports;

/// <summary>The numbers of the activity panel.</summary>
public sealed record ActivityStatistics(
    MonthlyActivity Contributions,
    OpenedAndClosed Issues,
    OpenedAndClosed PullRequests,
    MonthlyActivity Pushes,
    IReadOnlyCollection<Committer> TopCommitters,
    IReadOnlyCollection<(string Name, int Count)> TopIssueTypes,
    TimeSpan? TimeToMergeOfPeople,
    TimeSpan? TimeToMergeOfBots,
    IReadOnlyCollection<AccountActivity> TopPeople,
    IReadOnlyCollection<AccountActivity> TopBots)
{
    private const int _topNames = 4;
    private const int _topAccounts = 5;

    public static ActivityStatistics Calculate(RepositoryActivity activity, DateTimeOffset now)
    {
        var monthAgo = now.AddDays(-MonthlyActivity.Days);
        IReadOnlyCollection<Issue> issues = [.. activity.Issues.Where(static item => !item.IsPullRequest)];
        IReadOnlyCollection<Issue> pullRequests = [.. activity.Issues.Where(static item => item.IsPullRequest)];
        IReadOnlyCollection<Contribution> pushes = [.. activity.Events.Where(static e => e.IsPush).Select(static e => new Contribution(e.Actor, e.Timestamp))];
        IReadOnlyCollection<Contribution> contributions = [.. activity.Issues.Opened(), .. pushes];
        var active = contributions
            .Concat(activity.FindCommitsOfCodingAgents())
            .Where(contribution => contribution.Time > monthAgo)
            .ToLookup(static contribution => contribution.User.IsBot);
        var timesToMerge = pullRequests
            .Where(item => item.PullRequest!.MergedAt > monthAgo)
            .ToLookup(static item => item.User.IsBot, static item => item.PullRequest!.MergedAt!.Value - item.CreatedAt);

        return new(
            new(contributions, now),
            new(issues, now),
            new(pullRequests, now),
            new(pushes, now),
            activity.FindTopCommitters(_topNames),
            activity.FindTopIssueTypes(_topNames),
            timesToMerge[false].Median(),
            timesToMerge[true].Median(),
            active[false].FindMostActive(_topAccounts, now),
            active[true].FindMostActive(_topAccounts, now));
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

    extension(IEnumerable<TimeSpan> times)
    {
        public TimeSpan? Median() => FindMiddle([.. times.Order()]);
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
