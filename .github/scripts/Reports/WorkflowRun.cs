namespace HomeInventory.Scripts.Reports;

public sealed record WorkflowRun(int RunNumber, string Conclusion, DateTimeOffset RunStartedAt, DateTimeOffset UpdatedAt)
{
    public TimeSpan Duration => UpdatedAt - RunStartedAt;
}

public sealed record WorkflowRunsPage(IReadOnlyCollection<WorkflowRun> WorkflowRuns);
