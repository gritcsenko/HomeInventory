using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>The output of git diff --unified=0.</summary>
public sealed partial class Diff(IAsyncEnumerable<string> lines)
{
    private readonly IAsyncEnumerable<string> _lines = lines;

    /// <summary>Finds the lines that are new or changed, in the order of the diff.</summary>
    public async IAsyncEnumerable<SourceLine> FindChangedLinesAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        const string file = "+++ b/";
        var path = "";
        await foreach (var line in _lines.WithCancellation(cancellationToken))
        {
            if (line.StartsWith(file, StringComparison.Ordinal))
            {
                // Git ends a path that has spaces with a tab.
                path = line[file.Length..].TrimEnd('\t');
            }
            else if (HunkHeader.Match(line) is { Success: true, Groups: var groups })
            {
                var start = int.Parse(groups["start"].Value, CultureInfo.InvariantCulture);
                var count = groups["count"] is { Success: true, Value: var value } ? int.Parse(value, CultureInfo.InvariantCulture) : 1;
                foreach (var number in Enumerable.Range(start, count))
                {
                    yield return new(path, number);
                }
            }
        }
    }

    [GeneratedRegex(@"^@@ .*?\+(?<start>\d+)(,(?<count>\d+))?", RegexOptions.ExplicitCapture)]
    private static partial Regex HunkHeader { get; }
}
