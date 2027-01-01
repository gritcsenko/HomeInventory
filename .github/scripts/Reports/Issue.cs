namespace HomeInventory.Scripts.Reports;

/// <summary>An issue or a pull request. GitHub returns both as issues.</summary>
public sealed record Issue(Account User, DateTimeOffset CreatedAt, DateTimeOffset? ClosedAt, IReadOnlyCollection<Label> Labels, IssueType? Type = null, PullRequest? PullRequest = null)
{
    private const string _areaPrefix = "area | ";

    public bool IsPullRequest => PullRequest is not null;

    public DateTimeOffset? MergedAt => PullRequest?.MergedAt;

    public TimeSpan? TimeToMerge => MergedAt - CreatedAt;

    /// <summary>The parts of the project that the labels name, for example "Back end" for "area | back end".</summary>
    public IEnumerable<string> Areas =>
        from label in Labels
        where label.Name.StartsWith(_areaPrefix, StringComparison.Ordinal)
        let area = label.Name[_areaPrefix.Length..]
        select $"{char.ToUpperInvariant(area[0])}{area[1..]}";
}
