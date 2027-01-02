using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

public static partial class MarkdownExtensions
{
    private const int _minFenceLength = 3;

    /// <summary>Puts the lines in a code block. Its fence is longer than each run of backticks in the lines, so none of them ends the block.</summary>
    public static IEnumerable<string> ToCodeBlock(this IReadOnlyCollection<string> lines)
    {
        var fenceLength = lines
            .SelectMany(static line => Backticks.Matches(line))
            .Select(static run => run.Length + 1)
            .Append(_minFenceLength)
            .Max();
        var fence = new string('`', fenceLength);
        return [$"{fence}text", .. lines, fence];
    }

    [GeneratedRegex("`+")]
    private static partial Regex Backticks { get; }
}
