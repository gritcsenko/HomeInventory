namespace HomeInventory.Scripts.Reports;

public sealed record CoverageArtifact(long Id, string Commit, DateTimeOffset CreatedAt)
{
    public override string ToString() => $"{Id} {Commit} {CreatedAt:yyyy-MM-ddTHH:mm:ssZ}";
}
