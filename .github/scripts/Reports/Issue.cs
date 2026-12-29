namespace HomeInventory.Scripts.Reports;

/// <summary>An issue or a pull request. GitHub returns both as issues.</summary>
public sealed record Issue(Account User, DateTimeOffset CreatedAt, DateTimeOffset? ClosedAt, IssueType? Type = null, PullRequest? PullRequest = null)
{
    public bool IsPullRequest => PullRequest is not null;

    public DateTimeOffset? MergedAt => PullRequest?.MergedAt;

    public TimeSpan? TimeToMerge => MergedAt - CreatedAt;
}
