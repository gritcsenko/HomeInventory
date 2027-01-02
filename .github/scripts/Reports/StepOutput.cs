using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>The output of a failed step.</summary>
public sealed partial class StepOutput(IReadOnlyCollection<string> lines)
{
    /// <summary>The start of a line that is an error.</summary>
    public const string ErrorPrefix = "Error: ";

    private readonly IReadOnlyCollection<string> _lines = lines;

    /// <summary>Tells whether the output marks the cause of the failure. The exit code is not a cause.</summary>
    public bool MarksCause => _lines.Any(static line => FailedTest.IsMatch(line) || line.IsError);

    /// <summary>Finds the failed tests. The first line of each is its name, the others are the message and the location in our code.</summary>
    public IEnumerable<IEnumerable<string>> FindFailedTests() =>
        from line in _lines.Index()
        where FailedTest.IsMatch(line.Item)
        let details = _lines.Skip(line.Index + 1).TakeWhile(static detail => detail is "" or [' ', ' ', ..])
        select details.Where(static detail => detail.IsMessage || detail.IsFrameWithFile).Prepend(line.Item);

    public IEnumerable<string> TakeLast(int count) => _lines.TakeLast(count);

    [GeneratedRegex(@"^failed .+ \([\dhms ]+\)$")]
    private static partial Regex FailedTest { get; }
}

file static class Extensions
{
    private const string _exitCode = $"{StepOutput.ErrorPrefix}Process completed with exit code";
    private const string _testAssembly = "  from ";
    private const string _stackFrame = "    at ";
    private const string _file = " in ";

    extension(string line)
    {
        public bool IsError => line.StartsWith(StepOutput.ErrorPrefix, StringComparison.Ordinal) && !line.StartsWith(_exitCode, StringComparison.Ordinal);

        public bool IsMessage => line is not "" && !line.StartsWith(_testAssembly, StringComparison.Ordinal) && !line.StartsWith(_stackFrame, StringComparison.Ordinal);

        public bool IsFrameWithFile => line.StartsWith(_stackFrame, StringComparison.Ordinal) && line.Contains(_file, StringComparison.Ordinal);
    }
}
