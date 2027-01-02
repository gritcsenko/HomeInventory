using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>Tells why a workflow failed, as Markdown.</summary>
public sealed partial class FailureReport(string workflow, IEnumerable<FailedJob> jobs)
{
    private const int _maxLogLines = 40;
    private const int _maxLogLineLength = 200;

    private readonly string _workflow = workflow;
    private readonly IEnumerable<FailedJob> _jobs = jobs;

    public IEnumerable<string> Describe() =>
    [
        $"## {_workflow} failed",
        .. _jobs.SelectMany(DescribeJob),
    ];

    private static IEnumerable<string> DescribeJob(FailedJob failed) =>
    [
        "",
        $"### [{failed.Job.Name}]({failed.Job.HtmlUrl})",
        .. DescribeErrors(failed.Annotations),
        .. failed.Job.FailedSteps.SelectMany(step => DescribeStep(step, failed.Log)),
    ];

    private static IEnumerable<string> DescribeErrors(IEnumerable<Annotation> annotations)
    {
        var errors = FindErrors(annotations).ToArray();
        if (errors is [])
        {
            yield break;
        }

        yield return "";
        foreach (var line in ToCodeBlock(errors))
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

    private static IEnumerable<string> DescribeStep(JobStep step, JobLog log) =>
    [
        "",
        $"Failed step: {step.Name}",
        "",
        "<details><summary>End of the log</summary>",
        "",
        .. ToCodeBlock([.. log.FindLines(step).TakeLast(_maxLogLines).Select(Shorten)]),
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
