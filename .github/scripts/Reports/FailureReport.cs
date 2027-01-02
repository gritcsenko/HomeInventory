namespace HomeInventory.Scripts.Reports;

/// <summary>Tells why a workflow failed, as Markdown.</summary>
public sealed class FailureReport(string workflow, IEnumerable<FailedJob> jobs)
{
    private const int _maxCommentLength = 65_536;
    private const int _commentMargin = 536;

    private readonly string _workflow = workflow;
    private readonly IEnumerable<FailedJob> _jobs = jobs;

    private string Title => $"## ❌ {_workflow} failed";

    public IEnumerable<string> Describe()
    {
        IReadOnlyCollection<string> report = [Title, .. _jobs.SelectMany(static job => job.Describe())];
        return report.Sum(static line => line.Length + 1) <= _maxCommentLength - _commentMargin
            ? report
            :
            [
                Title,
                "",
                "The details are too long for a comment. Follow the links of the jobs to read them.",
                .. _jobs.SelectMany(static job => job.DescribeBriefly()),
            ];
    }
}
