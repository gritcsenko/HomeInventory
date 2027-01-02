using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>A line that a step wrote.</summary>
public sealed partial record OutputLine(string Text)
{
    /// <summary>The start of a line that is an error.</summary>
    public const string ErrorPrefix = "Error: ";

    private const string _exitCode = $"{ErrorPrefix}Process completed with exit code";
    private const string _indent = "  ";
    private const string _testAssembly = "  from ";
    private const string _stackFrame = "    at ";
    private const string _file = " in ";
    private const int _maxLength = 200;

    /// <summary>Tells whether the line is the name of a failed test.</summary>
    public bool IsFailedTest => FailedTest.IsMatch(Text);

    /// <summary>Tells whether the line is an error that says more than the exit code of the step.</summary>
    public bool IsError => StartsWith(ErrorPrefix) && !StartsWith(_exitCode);

    /// <summary>Tells whether the line can belong to the failed test above it.</summary>
    public bool IsTestDetail => Text is "" || StartsWith(_indent);

    /// <summary>Tells whether the line of a failed test is its message or a stack frame of our code. Only our code has a file.</summary>
    public bool IsTestCause => StartsWith(_stackFrame)
        ? Text.Contains(_file, StringComparison.Ordinal)
        : Text is not "" && !StartsWith(_testAssembly);

    public string Shorten() => Text.Length > _maxLength ? $"{Text[.._maxLength]}…" : Text;

    private bool StartsWith(string prefix) => Text.StartsWith(prefix, StringComparison.Ordinal);

    [GeneratedRegex(@"^failed .+ \([\dhms ]+\)$")]
    private static partial Regex FailedTest { get; }
}
