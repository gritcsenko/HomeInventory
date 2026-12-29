namespace HomeInventory.Scripts.Reports;

/// <summary>Shows how many of the changed lines are covered by unit tests, as Markdown.</summary>
public sealed class ChangedLinesCoverage(Diff diff, LcovReport report)
{
    private const string _title = "## Changed lines";

    public IEnumerable<string> Describe()
    {
        IReadOnlyCollection<SourceLine> measured = [.. diff.FindChangedLines().Where(report.Measures)];
        if (measured.Count == 0)
        {
            return [_title, "", "No changed lines are measured by the unit tests."];
        }

        IReadOnlyCollection<SourceLine> uncovered = [.. measured.Where(line => !report.Covers(line))];
        var covered = measured.Count - uncovered.Count;
        var percent = ((double)covered / measured.Count).ToPercent();
        IReadOnlyCollection<string> summary = [_title, "", $"{covered} of {measured.Count} changed lines are covered ({percent}%)."];
        return uncovered.Count == 0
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
                    .Select(static file => $"| {file.Key} | {string.Join(", ", file.ToRanges())} |"),
            ];
    }
}

file static class Extensions
{
    extension(IEnumerable<int> ascendingNumbers)
    {
        public IEnumerable<string> ToRanges() =>
            ascendingNumbers
                .Index()
                .GroupBy(static number => number.Item - number.Index, static number => number.Item)
                .Select(static range => (range.First(), range.Last()) switch
                {
                    var (first, last) when first == last => $"{first}",
                    var (first, last) => $"{first}–{last}",
                });
    }
}
