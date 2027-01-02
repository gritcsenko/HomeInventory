namespace HomeInventory.Scripts.Reports;

public sealed record JobStep(string Name, string? Conclusion, DateTimeOffset? StartedAt, DateTimeOffset? CompletedAt)
{
    private static readonly TimeSpan _precision = TimeSpan.FromSeconds(1);

    /// <summary>Tells whether the step could run at this time. GitHub rounds the times of a step down to a second, so another step can match too.</summary>
    public bool CouldRunAt(DateTimeOffset time) => time >= StartedAt && time < CompletedAt + _precision;

    /// <summary>Describes the failed step as Markdown, with the end of its output if the output does not mark the cause.</summary>
    public IEnumerable<string> Describe(StepOutput output) => output.MarksCause ? DescribeName() : DescribeName().Concat(output.DescribeEnd());

    public IEnumerable<string> DescribeName() => ["", $"Failed step: {Name}"];
}
