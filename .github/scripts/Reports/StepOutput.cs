namespace HomeInventory.Scripts.Reports;

/// <summary>The output of a failed step.</summary>
public sealed class StepOutput(IReadOnlyCollection<OutputLine> lines)
{
    private const int _maxEndLines = 40;

    public IReadOnlyCollection<OutputLine> Lines { get; } = lines;

    /// <summary>Tells whether the output marks the cause of the failure. The exit code is not a cause.</summary>
    public bool MarksCause => Lines.Any(static line => line.IsFailedTest || line.IsError);

    /// <summary>Finds the failed tests. The first line of each is its name, the others are the message and the location in our code.</summary>
    public IEnumerable<IEnumerable<OutputLine>> FindFailedTests() =>
        from line in Lines.Index()
        where line.Item.IsFailedTest
        let details = Lines.Skip(line.Index + 1).TakeWhile(static detail => detail.IsTestDetail)
        select details.Where(static detail => detail.IsTestCause).Prepend(line.Item);

    /// <summary>Describes the last lines as Markdown.</summary>
    public IEnumerable<string> DescribeEnd()
    {
        IReadOnlyCollection<string> end = [.. Lines.TakeLast(_maxEndLines).Select(static line => line.Shorten())];
        return ["", "<details open><summary>End of the log</summary>", "", .. end.ToCodeBlock(), "", "</details>"];
    }
}
