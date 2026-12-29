namespace HomeInventory.Scripts.Reports;

/// <summary>The activity of a repository. Needs at least 60 days of data, to compare the last 30 days with the 30 days before.</summary>
/// <param name="Issues">The issues and pull requests that changed.</param>
/// <param name="OpenIssues">All open issues and pull requests.</param>
/// <param name="Events">The pushes and other changes of branches.</param>
/// <param name="Commits">The commits of the last 30 days.</param>
public sealed record RepositoryActivity(
    IReadOnlyCollection<Issue> Issues,
    IReadOnlyCollection<Issue> OpenIssues,
    IReadOnlyCollection<RepositoryEvent> Events,
    IReadOnlyCollection<Commit> Commits)
{
    public IReadOnlyCollection<Committer> FindTopCommitters(int count) =>
    [
        .. Commits
            .Where(static commit => !commit.IsMerge)
            .SelectMany(static commit => commit.Authors.Nodes)
            .GroupBy(static author => author.Login, static author => author.User)
            .LargestFirst()
            .Take(count)
            .Select(static commits =>
            {
                CommitUser?[] users = [.. commits];
                return new Committer(commits.Key, users.OfType<CommitUser>().FirstOrDefault()?.AvatarUrl, users.Length);
            }),
    ];

    /// <summary>Finds the commits of coding agents, as contributions of bots.</summary>
    public IEnumerable<Contribution> FindCommitsOfCodingAgents() =>
        from commit in Commits
        where !commit.IsMerge
        from author in commit.Authors.Nodes
        where author.IsCodingAgent
        select new Contribution(new(author.Login, Account.Bot), commit.CommittedDate);

    public IReadOnlyCollection<(string Name, int Count)> FindTopIssueTypes(int count) =>
    [
        .. OpenIssues
            .Where(static item => !item.IsPullRequest)
            .GroupBy(static item => item.Type?.Name ?? "No type")
            .LargestFirst()
            .Take(count)
            .Select(static issues => (issues.Key, issues.Count())),
    ];
}
