namespace HomeInventory.Scripts.Reports;

/// <summary>The activity of a repository. Needs at least 60 days of data, to compare the last 30 days with the 30 days before.</summary>
/// <param name="Issues">The issues and pull requests that changed.</param>
/// <param name="OpenIssues">All open issues and pull requests.</param>
/// <param name="Events">The pushes and other changes of branches.</param>
/// <param name="Commits">The commits of the last 30 days.</param>
/// <param name="Avatars">The pictures of the authors by login, as data URIs.</param>
public sealed record RepositoryActivity(
    IReadOnlyCollection<Issue> Issues,
    IReadOnlyCollection<Issue> OpenIssues,
    IReadOnlyCollection<RepositoryEvent> Events,
    IReadOnlyCollection<Commit> Commits,
    IReadOnlyDictionary<string, string> Avatars);
