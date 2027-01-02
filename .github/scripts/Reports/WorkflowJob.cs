namespace HomeInventory.Scripts.Reports;

public sealed record WorkflowJob(long Id, string Name, Uri HtmlUrl, IReadOnlyCollection<JobStep> Steps)
{
    public IEnumerable<JobStep> FailedSteps => Steps.Where(static step => step.Conclusion == "failure");

    public IEnumerable<string> DescribeName() => ["", $"### 🔎 [{Name}]({HtmlUrl})"];
}
