using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>The output of a failed step.</summary>
public sealed partial class StepOutput(IReadOnlyCollection<string> lines)
{
    private readonly IReadOnlyCollection<string> _lines = lines;

    /// <summary>Tells whether the output marks the cause of the failure. The exit code is not a cause.</summary>
    public bool MarksCause => _lines.Any(static line => FailedTest.IsMatch(line) || (line.StartsWith("Error: ", StringComparison.Ordinal) && !line.StartsWith("Error: Process completed with exit code", StringComparison.Ordinal)));

    /// <summary>Finds the failed tests. The first line of each is its name, the others are the message and the location in our code.</summary>
    public IEnumerable<IEnumerable<string>> FindFailedTests() =>
        from line in _lines.Index()
        where FailedTest.IsMatch(line.Item)
        let details = _lines.Skip(line.Index + 1).TakeWhile(static detail => detail is "" or [' ', ' ', ..])
        select details.Where(IsUseful).Prepend(line.Item);

    public IEnumerable<string> TakeLast(int count) => _lines.TakeLast(count);

    // Only the stack frames of our code have a file.
    private static bool IsUseful(string detail) =>
        detail is not "" && !detail.StartsWith("  from ", StringComparison.Ordinal) && (!detail.StartsWith("    at ", StringComparison.Ordinal) || detail.Contains(" in ", StringComparison.Ordinal));

    [GeneratedRegex(@"^failed .+ \([\dhms ]+\)$")]
    private static partial Regex FailedTest { get; }
}
