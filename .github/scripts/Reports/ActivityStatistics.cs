namespace HomeInventory.Scripts.Reports;

/// <summary>The numbers of the activity panel.</summary>
public sealed record ActivityStatistics(
    ContributionCalendar Contributions,
    OpenedAndClosed Issues,
    OpenedAndClosed PullRequests,
    MonthlyActivity Pushes,
    IReadOnlyCollection<Committer> TopCommitters,
    IReadOnlyCollection<(string Name, int Count)> TopIssueTypes,
    PeopleAndBots<TimeSpan?> TimeToMerge,
    PeopleAndBots<IReadOnlyCollection<AccountActivity>> MostActive)
{
    public const int TopNames = 4;
    public const int TopAccounts = 5;

    public static ActivityStatistics Calculate(RepositoryActivity activity, DateTimeOffset now)
    {
        var monthAgo = now.AddDays(-MonthlyActivity.Days);
        var issues = activity.Issues.Where(static item => !item.IsPullRequest).AsReadOnly();
        var pullRequests = activity.Issues.Where(static item => item.IsPullRequest).AsReadOnly();
        var pushes = activity.Events.Where(static e => e.IsPush).Select(static e => new Contribution(e.Actor, e.Timestamp)).AsReadOnly();
        var contributions = activity.Issues.Opened().Concat(pushes).Concat(activity.FindCommitsOfCodingAgents()).AsReadOnly();
        var active = contributions.ToLookup(static contribution => contribution.User.IsBot);
        var timesToMerge = pullRequests
            .Where(item => item.MergedAt > monthAgo)
            .ToLookup(static item => item.User.IsBot, static item => item.TimeToMerge);

        return new(
            Contributions: new(contributions, now),
            Issues: new(issues, now),
            PullRequests: new(pullRequests, now),
            Pushes: new(pushes, now),
            TopCommitters: activity.FindTopCommitters(TopNames, since: monthAgo),
            TopIssueTypes: activity.FindTopIssueTypes(TopNames),
            TimeToMerge: new(People: timesToMerge[false].Median(), Bots: timesToMerge[true].Median()),
            MostActive: new(People: active[false].FindMostActive(TopAccounts, now), Bots: active[true].FindMostActive(TopAccounts, now)));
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
                .Select(group => new AccountActivity(group.Key, new(group, now)))
                .Where(static account => account.Contributions.Total > 0)
                .OrderByDescending(static account => account.Contributions.Total)
                .ThenBy(static account => account.Login, StringComparer.Ordinal)
                .Take(count),
        ];
    }

    extension(IEnumerable<TimeSpan?> times)
    {
        /// <summary>Finds the middle time, or the longer of the two middle times.</summary>
        public TimeSpan? Median()
        {
            var ordered = times.Order().AsReadOnly();
            return ordered.ElementAtOrDefault(ordered.Count / 2);
        }
    }
}
