namespace HomeInventory.Scripts.Reports;

/// <summary>A failed job with everything that tells why it failed.</summary>
public sealed record FailedJob(WorkflowJob Job, IReadOnlyCollection<Annotation> Annotations, JobLog Log)
{
    private const int _maxErrors = 30;

    /// <summary>Describes the job with the messages of its failed tests and the output of its failed steps, as Markdown.</summary>
    public IEnumerable<string> Describe() =>
    [
        .. Job.DescribeName(),
        .. DescribeErrors(static test => string.Join('\n', test.Select(static line => line.Shorten()))),
        .. Job.FailedSteps.SelectMany(step => step.Describe(Log.ReadOutput(step))),
    ];

    /// <summary>Describes the job with the names of its failed tests and failed steps, as Markdown.</summary>
    public IEnumerable<string> DescribeBriefly() =>
    [
        .. Job.DescribeName(),
        .. DescribeErrors(static test => test.First().Shorten()),
        .. Job.FailedSteps.SelectMany(static step => step.DescribeName()),
    ];

    private IEnumerable<string> DescribeErrors(Func<IEnumerable<OutputLine>, string> describeTest)
    {
        IReadOnlyCollection<string> errors = [.. FindFailedTests().Select(describeTest).Concat(FindErrors()).Distinct()];
        if (errors.Count == 0)
        {
            yield break;
        }

        yield return "";
        IReadOnlyCollection<string> lines = [.. errors.Limit(_maxErrors).SelectMany(static error => error.Split('\n'))];
        foreach (var line in lines.ToCodeBlock())
        {
            yield return line;
        }
    }

    private IEnumerable<IEnumerable<OutputLine>> FindFailedTests() =>
        Job.FailedSteps.SelectMany(step => Log.ReadOutput(step).FindFailedTests());

    private IEnumerable<string> FindErrors() =>
        from annotation in Annotations
        where annotation.IsCause
        orderby annotation.Path, annotation.StartLine
        select annotation.Describe();
}

file static class Extensions
{
    public static IEnumerable<string> Limit(this IReadOnlyCollection<string> errors, int max)
    {
        foreach (var error in errors.Take(max))
        {
            yield return error;
        }

        if (errors.Count > max)
        {
            yield return $"… and {errors.Count - max} more";
        }
    }
}
