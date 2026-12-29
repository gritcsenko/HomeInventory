namespace HomeInventory.Scripts.Reports;

/// <summary>The coverage reports of main, by commit.</summary>
public sealed class CoverageArtifacts(IEnumerable<Artifact> artifacts)
{
    private readonly ILookup<string, Artifact> _reports = artifacts
        .Where(static artifact => artifact is { Expired: false, WorkflowRun: { HeadBranch: "main", IsFork: false } })
        .ToLookup(static artifact => artifact.WorkflowRun.HeadSha);

    /// <summary>Finds the first report of each commit. Skips commits without a report.</summary>
    public IEnumerable<CoverageArtifact> Find(IEnumerable<string> commits) =>
        from commit in commits
        from report in _reports[commit].OrderBy(static artifact => artifact.CreatedAt).Take(1)
        select new CoverageArtifact(report.Id, commit, report.CreatedAt);
}

public sealed record CoverageArtifact(long Id, string Commit, DateTimeOffset CreatedAt)
{
    public override string ToString() => $"{Id} {Commit} {CreatedAt:yyyy-MM-ddTHH:mm:ssZ}";
}
