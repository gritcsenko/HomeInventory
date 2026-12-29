namespace HomeInventory.Scripts.Reports;

/// <summary>Shows how many of the changed lines are covered by unit tests, as Markdown.</summary>
public sealed class ChangedLinesCoverage(Diff diff, LcovReport report)
{
    private const string _title = "## Changed lines";

    public IEnumerable<string> Describe()
    {
        var measured = diff.FindChangedLines().Where(report.Measures).ToArray();
        if (measured is [])
        {
            return [_title, "", "No changed lines are measured by the unit tests."];
        }

        var uncovered = measured.Where(line => !report.Covers(line)).ToArray();
        var covered = measured.Length - uncovered.Length;
        var percent = ((double)covered / measured.Length).ToPercent();
        string[] summary = [_title, "", $"{covered} of {measured.Length} changed lines are covered ({percent}%)."];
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
                .Select(static range =>
                {
                    int[] numbers = [.. range];
                    return numbers is [var single] ? $"{single}" : $"{numbers[0]}–{numbers[^1]}";
                });
    }
}
