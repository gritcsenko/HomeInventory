namespace HomeInventory.Scripts.Reports;

/// <summary>The numbers of the activity panel.</summary>
public sealed record ActivityStatistics(
    ContributionCalendar Contributions,
    OpenedAndClosed Issues,
    OpenedAndClosed PullRequests,
    MonthlyActivity Pushes,
    IReadOnlyCollection<(string Name, int Count)> OpenIssueTypes,
    IReadOnlyCollection<(string Name, int Count)> ClosedIssueTypes,
    IReadOnlyCollection<(string Name, int Count)> MergedAreas,
    IReadOnlyCollection<AccountActivity> Contributors)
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
        var calendar = new ContributionCalendar(contributions, now);
        var authors = activity.FindAuthors(calendar);
        var timesToMerge = pullRequests
            .Where(item => item.MergedAt is { } mergedAt && calendar.Includes(mergedAt))
            .ToLookup(static item => item.User.Login, static item => item.TimeToMerge);

        return new(
            Contributions: calendar,
            Issues: new(issues, now),
            PullRequests: new(pullRequests, now),
            Pushes: new(pushes, now),
            OpenIssueTypes: activity.OpenIssues.Where(static item => !item.IsPullRequest).CountByType(TopNames),
            ClosedIssueTypes: issues.Where(item => item.ClosedAt > monthAgo).CountByType(TopNames),
            MergedAreas: pullRequests.Where(item => item.MergedAt > monthAgo).CountByArea(TopNames),
            Contributors:
            [
                .. contributions.FindMostActive(TopAccounts, now)
                    .Select(account => new AccountActivity(CreateCommitter(account.Login), account.Contributions, timesToMerge[account.Login].Median())),
            ]);

        Committer CreateCommitter(string login)
        {
            var users = authors[login].AsReadOnly();
            return new(login, users.OfType<CommitUser>().FirstOrDefault()?.AvatarUrl, users.Count);
        }
    }
}

file static class Extensions
{
    extension(IEnumerable<Contribution> contributions)
    {
        /// <summary>Finds the accounts with the most contributions, people first.</summary>
        public IEnumerable<(string Login, ContributionCalendar Contributions)> FindMostActive(int count, DateTimeOffset now) =>
            contributions
                .GroupBy(static contribution => contribution.User)
                .Select(group => (User: group.Key, Contributions: new ContributionCalendar(group, now)))
                .Where(static account => account.Contributions.Total > 0)
                .OrderByDescending(static account => account.Contributions.Total)
                .ThenBy(static account => account.User.Login, StringComparer.Ordinal)
                .Take(count)
                .OrderBy(static account => account.User.IsBot)
                .Select(static account => (account.User.Login, account.Contributions));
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
