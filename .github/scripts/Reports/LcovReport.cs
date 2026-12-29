using System.Globalization;

namespace HomeInventory.Scripts.Reports;

/// <summary>The LCOV report of Coverlet.</summary>
/// <param name="lines">The lines of the report.</param>
/// <param name="root">The directory of the repository in the paths of the report, with a slash at the end.</param>
public sealed class LcovReport(IEnumerable<string> lines, string root)
{
    private readonly Dictionary<SourceLine, int> _hits = ReadHits(lines, root);

    public bool Measures(SourceLine line) => _hits.ContainsKey(line);

    public bool Covers(SourceLine line) => _hits[line] > 0;

    private static Dictionary<SourceLine, int> ReadHits(IEnumerable<string> lines, string root)
    {
        const string file = "SF:";
        const string data = "DA:";
        var hits = new Dictionary<SourceLine, int>();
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
                hits[new(path, int.Parse(fields[0], CultureInfo.InvariantCulture))] = int.Parse(fields[1], CultureInfo.InvariantCulture);
            }
        }

        return hits;
    }
}
