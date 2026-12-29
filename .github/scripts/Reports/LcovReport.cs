using System.Globalization;
using System.Runtime.CompilerServices;

namespace HomeInventory.Scripts.Reports;

/// <summary>The LCOV report of Coverlet.</summary>
public sealed class LcovReport
{
    private readonly ILookup<SourceLine, int> _hits;

    private LcovReport(ILookup<SourceLine, int> hits) => _hits = hits;

    /// <summary>Reads the report.</summary>
    /// <param name="lines">The lines of the report.</param>
    /// <param name="root">The directory of the repository in the paths of the report, with a slash at the end.</param>
    /// <param name="cancellationToken">Stops the reading.</param>
    public static async Task<LcovReport> ReadAsync(IAsyncEnumerable<string> lines, string root, CancellationToken cancellationToken = default) =>
        new(await ReadHitsAsync(lines, root, cancellationToken)
            .ToLookupAsync(static measured => measured.Line, static measured => measured.Hits, cancellationToken: cancellationToken));

    public bool Measures(SourceLine line) => _hits.Contains(line);

    public bool Covers(SourceLine line) => _hits[line].Last() > 0;

    private static async IAsyncEnumerable<(SourceLine Line, int Hits)> ReadHitsAsync(
        IAsyncEnumerable<string> lines,
        string root,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        const string file = "SF:";
        const string data = "DA:";
        var path = "";
        await foreach (var line in lines.WithCancellation(cancellationToken))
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
