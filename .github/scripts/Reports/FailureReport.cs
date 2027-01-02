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

file static class Extensions
{
    private const int _maxErrors = 30;
    private const int _maxLogLines = 40;
    private const int _maxLineLength = 200;

    extension(FailedJob failed)
    {
        public IEnumerable<string> Describe() =>
        [
            .. failed.Job.DescribeName(),
            .. failed.DescribeErrors(static test => string.Join('\n', test.Select(static line => line.Shorten()))),
            .. failed.Job.FailedSteps.SelectMany(step => step.Describe(failed.Log.ReadOutput(step))),
        ];

        public IEnumerable<string> DescribeBriefly() =>
        [
            .. failed.Job.DescribeName(),
            .. failed.DescribeErrors(static test => test.First()),
            .. failed.Job.FailedSteps.SelectMany(static step => step.DescribeName()),
        ];

        private IEnumerable<string> DescribeErrors(Func<IEnumerable<string>, string> describeTest)
        {
            IReadOnlyCollection<string> errors = [.. failed.FindFailedTests().Select(describeTest).Concat(failed.FindErrors()).Distinct()];
            if (errors.Count == 0)
            {
                yield break;
            }

            yield return "";
            IReadOnlyCollection<string> lines = [.. errors.Limit().SelectMany(static error => error.Split('\n'))];
            foreach (var line in lines.ToCodeBlock())
            {
                yield return line;
            }
        }
    }

    extension(JobStep step)
    {
        private IEnumerable<string> Describe(StepOutput output) =>
            output.MarksCause ? step.DescribeName() : step.DescribeName().Concat(output.DescribeEnd());

        private IEnumerable<string> DescribeName() => ["", $"Failed step: {step.Name}"];
    }

    private static IEnumerable<string> DescribeName(this WorkflowJob job) => ["", $"### 🔎 [{job.Name}]({job.HtmlUrl})"];

    private static IEnumerable<string> DescribeEnd(this StepOutput output)
    {
        IReadOnlyCollection<string> lines = [.. output.TakeLast(_maxLogLines).Select(static line => line.Shorten())];
        return ["", "<details open><summary>End of the log</summary>", "", .. lines.ToCodeBlock(), "", "</details>"];
    }

    private static IEnumerable<string> Limit(this IReadOnlyCollection<string> errors)
    {
        foreach (var error in errors.Take(_maxErrors))
        {
            yield return error;
        }

        if (errors.Count > _maxErrors)
        {
            yield return $"… and {errors.Count - _maxErrors} more";
        }
    }

    private static string Shorten(this string line) => line.Length > _maxLineLength ? $"{line[.._maxLineLength]}…" : line;
}
