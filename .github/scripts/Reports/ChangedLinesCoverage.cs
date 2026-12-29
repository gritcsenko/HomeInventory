using System.Globalization;
using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>Shows how many of the changed lines are covered by unit tests, as Markdown.</summary>
public static partial class ChangedLinesCoverage
{
    private const string Title = "## Changed lines";

    /// <param name="diff">The output of git diff --unified=0.</param>
    /// <param name="lcov">The LCOV report of Coverlet.</param>
    /// <param name="root">The directory of the repository in the paths of <paramref name="lcov"/>, with a slash at the end.</param>
    public static IEnumerable<string> Describe(IEnumerable<string> diff, IEnumerable<string> lcov, string root)
    {
        var hits = ReadHits(lcov, root);
        var measured = ReadChangedLines(diff).Where(hits.ContainsKey).ToArray();
        if (measured is [])
        {
            return [Title, "", "No changed lines are measured by the unit tests."];
        }

        var uncovered = measured.Where(line => hits[line] == 0).ToArray();
        var covered = measured.Length - uncovered.Length;
        var percent = ((double)covered / measured.Length).ToPercent();
        string[] summary = [Title, "", $"{covered} of {measured.Length} changed lines are covered ({percent}%)."];
        return uncovered is []
            ? summary
            :
            [
                .. summary,
                "",
                "| File | Lines not covered |",
                "|:---|:---|",
                .. uncovered
                    .GroupBy(static line => line.Path, static line => line.Number)
                    .OrderBy(static file => file.Key, StringComparer.Ordinal)
                    .Select(static file => $"| {file.Key} | {string.Join(", ", Ranges(file))} |"),
            ];
    }

    private static IEnumerable<string> Ranges(IEnumerable<int> ascendingNumbers) =>
        ascendingNumbers
            .Index()
            .GroupBy(static number => number.Item - number.Index, static number => number.Item)
            .Select(static range => range.First() == range.Last() ? $"{range.First()}" : $"{range.First()}–{range.Last()}");

    private static Dictionary<SourceLine, int> ReadHits(IEnumerable<string> lcov, string root)
    {
        const string file = "SF:";
        const string data = "DA:";
        var hits = new Dictionary<SourceLine, int>();
        var path = "";
        foreach (var line in lcov)
        {
            if (line.StartsWith(file, StringComparison.Ordinal))
            {
                path = line[(file.Length + root.Length)..];
            }
            else if (line.StartsWith(data, StringComparison.Ordinal))
            {
                var fields = line[data.Length..].Split(',');
                hits[new(path, int.Parse(fields[0], CultureInfo.InvariantCulture))] = int.Parse(fields[1], CultureInfo.InvariantCulture);
            }
        }

        return hits;
    }

    private static IEnumerable<SourceLine> ReadChangedLines(IEnumerable<string> diff)
    {
        const string file = "+++ b/";
        var path = "";
        foreach (var line in diff)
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

    private readonly record struct SourceLine(string Path, int Number);
}
