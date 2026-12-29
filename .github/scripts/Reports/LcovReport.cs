using System.Globalization;

namespace HomeInventory.Scripts.Reports;

/// <summary>The LCOV report of Coverlet.</summary>
/// <param name="lines">The lines of the report.</param>
/// <param name="root">The directory of the repository in the paths of the report, with a slash at the end.</param>
public sealed class LcovReport(IEnumerable<string> lines, string root)
{
    private readonly ILookup<SourceLine, int> _hits = ReadHits(lines, root).ToLookup(static measured => measured.Line, static measured => measured.Hits);

    public bool Measures(SourceLine line) => _hits.Contains(line);

    public bool Covers(SourceLine line) => _hits[line].Last() > 0;

    private static IEnumerable<(SourceLine Line, int Hits)> ReadHits(IEnumerable<string> lines, string root)
    {
        const string file = "SF:";
        const string data = "DA:";
        var path = "";
        foreach (var line in lines)
        {
            if (line.StartsWith(file, StringComparison.Ordinal))
            {
                path = line[(file.Length + root.Length)..];
            }
            else if (line.StartsWith(data, StringComparison.Ordinal))
            {
                var fields = line[data.Length..].Split(',');
                yield return (new(path, int.Parse(fields[0], CultureInfo.InvariantCulture)), int.Parse(fields[1], CultureInfo.InvariantCulture));
            }
        }
    }
}
