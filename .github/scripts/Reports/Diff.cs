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
        var path = "";
        await foreach (var line in _lines.WithCancellation(cancellationToken))
        {
            switch (line.Split(' ', 2))
            {
                case ["+++", ['b', '/', .. var file]]:
                    // Git ends a path that has spaces with a tab.
                    path = file.TrimEnd('\t');
                    break;
                case ["@@", _]:
                    var groups = HunkHeader.Match(line).Groups;
                    var start = int.Parse(groups["start"].Value, CultureInfo.InvariantCulture);
                    var count = groups["count"] is { Success: true, Value: var value } ? int.Parse(value, CultureInfo.InvariantCulture) : 1;
                    foreach (var number in Enumerable.Range(start, count))
                    {
                        yield return new(path, number);
                    }

                    break;
            }
        }
    }

    [GeneratedRegex(@"^@@ .*?\+(?<start>\d+)(,(?<count>\d+))?", RegexOptions.ExplicitCapture)]
    private static partial Regex HunkHeader { get; }
}
