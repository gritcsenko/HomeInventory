namespace HomeInventory.Scripts.Reports;

public sealed record Artifact(long Id, bool Expired, DateTimeOffset CreatedAt, ArtifactRun WorkflowRun);
