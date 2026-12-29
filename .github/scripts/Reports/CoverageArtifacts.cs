namespace HomeInventory.Scripts.Reports;

/// <summary>Finds the coverage reports of commits.</summary>
public static class CoverageArtifacts
{
    public static IEnumerable<CoverageArtifact> Find(IEnumerable<Artifact> artifacts, IEnumerable<string> commits) =>
        commits.GroupJoin(
                artifacts.Where(static artifact => artifact is { Expired: false, WorkflowRun: { HeadBranch: "main", IsFork: false } }),
                static commit => commit,
                static artifact => artifact.WorkflowRun.HeadSha,
                static (commit, reports) => reports
                    .OrderBy(static artifact => artifact.CreatedAt)
                    .Take(1)
                    .Select(artifact => new CoverageArtifact(artifact.Id, commit, artifact.CreatedAt)))
            .SelectMany(static report => report);
}

public sealed record CoverageArtifact(long Id, string Commit, DateTimeOffset CreatedAt)
{
    public override string ToString() => $"{Id} {Commit} {CreatedAt:yyyy-MM-ddTHH:mm:ssZ}";
}
