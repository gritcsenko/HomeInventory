namespace HomeInventory.Scripts.Reports;

/// <summary>Compares the code coverage of a pull request with main as a Markdown table.</summary>
public static class CoverageChanges
{
    public static IEnumerable<string> Describe(CoverageReport before, CoverageReport after, string baseCommit) =>
    [
        "## Coverage changes",
        "",
        $"Compared with {baseCommit}.",
        "",
        "| Assembly | Lines | Branches |",
        "|:---|---:|---:|",
        Row("**Total**", before.Summary.LineCoverage, after.Summary.LineCoverage, before.Summary.BranchCoverage, after.Summary.BranchCoverage),
        .. before.Coverage.Assemblies
            .FullJoin(after.Coverage.Assemblies, static a => a.Name, static a => a.Name, static (old, current) => (Old: old, Current: current))
            .Where(static pair => pair.Old != pair.Current)
            .Select(static pair => (Name: (pair.Old ?? pair.Current)!.Name, pair.Old, pair.Current))
            .OrderBy(static pair => pair.Name, StringComparer.Ordinal)
            .Select(static pair => Row(pair.Name, pair.Old?.Coverage, pair.Current?.Coverage, pair.Old?.BranchCoverage, pair.Current?.BranchCoverage)),
    ];

    private static string Row(string name, double? linesBefore, double? linesAfter, double? branchesBefore, double? branchesAfter) =>
        $"| {name} | {Cell(linesBefore, linesAfter)} | {Cell(branchesBefore, branchesAfter)} |";

    private static string Cell(double? before, double? after) =>
        (before, after) switch
        {
            (null, null) => "–",
            (null, { } current) => $"{current}% (new)",
            ({ }, null) => "removed",
            ({ } old, { } current) => $"{current}% ({(current - old).RoundToTenth():+0.#;-0.#;±0})",
        };
}
