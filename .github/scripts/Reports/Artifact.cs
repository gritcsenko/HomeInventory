namespace HomeInventory.Scripts.Reports;

public sealed record Artifact(long Id, bool Expired, DateTimeOffset CreatedAt, ArtifactRun WorkflowRun);

public sealed record ArtifactRun(string HeadBranch, string HeadSha, long RepositoryId, long HeadRepositoryId)
{
    public bool IsFork => HeadRepositoryId != RepositoryId;
}

public sealed record ArtifactsPage(IReadOnlyCollection<Artifact> Artifacts);
