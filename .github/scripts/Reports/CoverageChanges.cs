namespace HomeInventory.Scripts.Reports;

/// <summary>Compares the code coverage of a pull request with main as a Markdown table.</summary>
public sealed class CoverageChanges(CoverageReport before, CoverageReport after)
{
    private readonly CoverageReport _before = before;
    private readonly CoverageReport _after = after;

    public IEnumerable<string> Describe(string baseCommit) =>
    [
        "## Coverage changes",
        "",
        $"Compared with {baseCommit}.",
        "",
        "| Assembly | Lines | Branches |",
        "|:---|---:|---:|",
        Row("**Total**", _before.Summary.LineCoverage, _after.Summary.LineCoverage, _before.Summary.BranchCoverage, _after.Summary.BranchCoverage),
        .. DescribeAssemblies(),
    ];

    private IEnumerable<string> DescribeAssemblies()
    {
        var old = _before.Coverage.Assemblies.ToDictionary(static assembly => assembly.Name);
        var current = _after.Coverage.Assemblies.ToDictionary(static assembly => assembly.Name);
        return
            from name in old.Keys.Union(current.Keys).Order(StringComparer.Ordinal)
            let assembly = (Old: old.GetValueOrDefault(name), Current: current.GetValueOrDefault(name))
            where assembly.Old != assembly.Current
            select Row(name, assembly.Old?.Coverage, assembly.Current?.Coverage, assembly.Old?.BranchCoverage, assembly.Current?.BranchCoverage);
    }

    private static string Row(string name, double? linesBefore, double? linesAfter, double? branchesBefore, double? branchesAfter) =>
        $"| {name} | {Cell(linesBefore, linesAfter)} | {Cell(branchesBefore, branchesAfter)} |";

    private static string Cell(double? before, double? after) =>
        (before, after) switch
        {
            (null, null) => "–",
            (null, { } current) => $"{current}% (new)",
            ({ }, null) => "removed",
            ({ } old, { } current) => $"{current}% ({(current - old).RoundTo(10):+0.#;-0.#;±0})",
        };
}
