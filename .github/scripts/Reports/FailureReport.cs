using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>Tells why a workflow failed, as Markdown.</summary>
public sealed partial class FailureReport(string workflow, IEnumerable<FailedJob> jobs)
{
    // A comment in GitHub can have 65,536 characters. The action that adds it needs some of them.
    private const int _maxLength = 65_000;
    private const int _maxErrors = 30;
    private const int _maxLogLines = 40;
    private const int _maxLogLineLength = 200;

    private readonly string _workflow = workflow;
    private readonly IEnumerable<FailedJob> _jobs = jobs;

    private string Title => $"## {_workflow} failed";

    public IEnumerable<string> Describe()
    {
        IReadOnlyCollection<string> report = [Title, .. _jobs.SelectMany(DescribeJob)];
        return report.Sum(static line => line.Length + 1) <= _maxLength
            ? report
            :
            [
                Title,
                "",
                "The details are too long for a comment. Follow the links of the jobs to read them.",
                .. _jobs.SelectMany(DescribeJobBriefly),
            ];
    }

    private static IEnumerable<string> DescribeJob(FailedJob failed) =>
    [
        .. DescribeName(failed.Job),
        .. DescribeErrors(FindFailedTests(failed).Select(static test => string.Join('\n', test.Select(Shorten))), failed.Annotations),
        .. failed.Job.FailedSteps.SelectMany(step => DescribeStep(step, failed.Log.ReadOutput(step))),
    ];

    private static IEnumerable<string> DescribeJobBriefly(FailedJob failed) =>
    [
        .. DescribeName(failed.Job),
        .. DescribeErrors(FindFailedTests(failed).Select(static test => test.First()), failed.Annotations),
        .. failed.Job.FailedSteps.SelectMany(DescribeStep),
    ];

    private static IEnumerable<string> DescribeName(WorkflowJob job) => ["", $"### [{job.Name}]({job.HtmlUrl})"];

    private static IEnumerable<IEnumerable<string>> FindFailedTests(FailedJob failed) =>
        failed.Job.FailedSteps.SelectMany(step => failed.Log.ReadOutput(step).FindFailedTests());

    private static IEnumerable<string> DescribeErrors(IEnumerable<string> failedTests, IEnumerable<Annotation> annotations)
    {
        IReadOnlyCollection<string> errors = [.. failedTests.Concat(FindErrors(annotations)).Distinct()];
        if (errors.Count == 0)
        {
            yield break;
        }

        yield return "";
        foreach (var line in ToCodeBlock([.. Limit(errors).SelectMany(static error => error.Split('\n'))]))
        {
            yield return line;
        }
    }

    // The exit code says nothing that the failed step does not say. GitHub uses the path .github for an error that belongs to no file.
    private static IEnumerable<string> FindErrors(IEnumerable<Annotation> annotations) =>
        from annotation in annotations
        where annotation.AnnotationLevel == "failure" && !annotation.Message.StartsWith("Process completed with exit code", StringComparison.Ordinal)
        orderby annotation.Path, annotation.StartLine
        select annotation.Path == ".github" ? annotation.Message : $"{annotation.Path}:{annotation.StartLine}: {annotation.Message}";

    private static IEnumerable<string> Limit(IReadOnlyCollection<string> errors)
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

    private static IEnumerable<string> DescribeStep(JobStep step, StepOutput output) =>
        output.MarksCause ? DescribeStep(step) : DescribeStep(step).Concat(DescribeEnd(output));

    private static IEnumerable<string> DescribeStep(JobStep step) => ["", $"Failed step: {step.Name}"];

    private static IEnumerable<string> DescribeEnd(StepOutput output) =>
    [
        "",
        "<details open><summary>End of the log</summary>",
        "",
        .. ToCodeBlock([.. output.TakeLast(_maxLogLines).Select(Shorten)]),
        "",
        "</details>",
    ];

    private static string Shorten(string line) => line.Length > _maxLogLineLength ? $"{line[.._maxLogLineLength]}…" : line;

    private static IEnumerable<string> ToCodeBlock(IReadOnlyCollection<string> lines)
    {
        // A fence must be longer than each run of backticks in the block. Otherwise the block ends there.
        var longest = lines.SelectMany(static line => Backticks.Matches(line)).Select(static run => run.Length).Append(2).Max();
        var fence = new string('`', longest + 1);
        return [$"{fence}text", .. lines, fence];
    }

    [GeneratedRegex("`+")]
    private static partial Regex Backticks { get; }
}
