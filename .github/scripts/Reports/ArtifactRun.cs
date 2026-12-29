namespace HomeInventory.Scripts.Reports;

public sealed record ArtifactRun(string HeadBranch, string HeadSha, long RepositoryId, long HeadRepositoryId)
{
    public bool IsFork => HeadRepositoryId != RepositoryId;
}
