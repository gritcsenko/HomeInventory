namespace HomeInventory.Scripts.Reports;

/// <summary>The numbers of the activity panel.</summary>
public sealed record ActivityStatistics(
    MonthlyActivity Contributions,
    OpenedAndClosed Issues,
    OpenedAndClosed PullRequests,
    MonthlyActivity Pushes,
    IReadOnlyList<Committer> TopCommitters,
    IReadOnlyList<(string Name, int Count)> TopIssueTypes,
    TimeSpan? TimeToMergeOfPeople,
    TimeSpan? TimeToMergeOfBots,
    IReadOnlyList<AccountActivity> TopPeople,
    IReadOnlyList<AccountActivity> TopBots)
{
    private const int TopNames = 4;
    private const int TopAccounts = 5;

    public static ActivityStatistics Calculate(RepositoryActivity activity, DateTimeOffset now)
    {
        var monthAgo = now.AddDays(-MonthlyActivity.Days);
        var items = activity.Issues.ToLookup(static item => item.IsPullRequest);
        Contribution[] pushes = [.. activity.Events.Where(static e => e.IsPush).Select(static e => new Contribution(e.Actor, e.Timestamp))];
        Contribution[] contributions = [.. activity.Issues.Opened(), .. pushes];
        AuthoredCommit[] commits =
        [
            .. from commit in activity.Commits
               where !commit.IsMerge
               from author in commit.Authors.Nodes
               select new AuthoredCommit(author, commit.CommittedDate),
        ];
        var active = contributions
            .Concat(commits.Where(static commit => commit.Author.IsCodingAgent).Select(static commit => commit.ToContributionOfBot()))
            .Where(contribution => contribution.Time > monthAgo)
            .ToLookup(static contribution => contribution.User.IsBot);
        var timesToMerge = items[true]
            .Where(item => item.PullRequest!.MergedAt > monthAgo)
            .ToLookup(static item => item.User.IsBot, static item => item.PullRequest!.MergedAt!.Value - item.CreatedAt);

        return new(
            new(contributions, now),
            OpenedAndClosed.Count(items[false], now),
            OpenedAndClosed.Count(items[true], now),
            new(pushes, now),
            FindTopCommitters(commits),
            FindTopTypes(activity.OpenIssues),
            timesToMerge[false].Median(),
            timesToMerge[true].Median(),
            FindMostActive(active[false], now),
            FindMostActive(active[true], now));
    }

    private static Committer[] FindTopCommitters(IEnumerable<AuthoredCommit> commits) =>
    [
        .. commits
            .GroupBy(static commit => commit.Author.Login, static commit => commit.Author.User)
            .LargestFirst()
            .Take(TopNames)
            .Select(static users => new Committer(users.Key, users.OfType<CommitUser>().FirstOrDefault()?.AvatarUrl, users.Count())),
    ];

    private static (string Name, int Count)[] FindTopTypes(IEnumerable<Issue> openIssues) =>
    [
        .. openIssues
            .Where(static item => !item.IsPullRequest)
            .GroupBy(static item => item.Type?.Name ?? "No type")
            .LargestFirst()
            .Take(TopNames)
            .Select(static issues => (issues.Key, issues.Count())),
    ];

    private static AccountActivity[] FindMostActive(IEnumerable<Contribution> contributions, DateTimeOffset now) =>
    [
        .. contributions
            .GroupBy(static contribution => contribution.User.Login)
            .LargestFirst()
            .Take(TopAccounts)
            .Select(group => new AccountActivity(group.Key, new MonthlyActivity(group, now).All)),
    ];

    private readonly record struct AuthoredCommit(CommitAuthor Author, DateTimeOffset Time)
    {
        public Contribution ToContributionOfBot() => new(new(Author.Login, Account.Bot), Time);
    }
}

/// <summary>An author with the number of their commits. An author that is unknown to GitHub has no avatar.</summary>
public sealed record Committer(string Login, Uri? AvatarUrl, int Commits);

public sealed record AccountActivity(string Login, IReadOnlyList<int> Days);

public sealed record OpenedAndClosed(MonthlyActivity Opened, MonthlyActivity Closed)
{
    public double Ratio => Divide(Opened.Total, Closed.Total);

    public double RatioBefore => Divide(Opened.TotalBefore, Closed.TotalBefore);

    public static OpenedAndClosed Count(IEnumerable<Issue> items, DateTimeOffset now) => new(new(items.Opened(), now), new(items.Closed(), now));

    private static double Divide(int opened, int closed) => closed == 0 ? 0 : ((double)opened / closed).RoundToHundredth();
}

file static class Extensions
{
    extension(IEnumerable<Issue> items)
    {
        public IEnumerable<Contribution> Opened() => items.Select(static item => new Contribution(item.User, item.CreatedAt));

        public IEnumerable<Contribution> Closed() =>
            items.Where(static item => item.ClosedAt is not null).Select(static item => new Contribution(item.User, item.ClosedAt!.Value));
    }

    extension(IEnumerable<TimeSpan> times)
    {
        public TimeSpan? Median()
        {
            TimeSpan[] ordered = [.. times.Order()];
            return ordered is [] ? null : ordered[ordered.Length / 2];
        }
    }
}
