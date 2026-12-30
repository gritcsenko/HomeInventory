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
        "| Assembly | Lines | Branches | Methods |",
        "|:---|---:|---:|---:|",
        Row(
            "**Total**",
            new(_before.Summary.LineCoverage, _after.Summary.LineCoverage),
            new(_before.Summary.BranchCoverage, _after.Summary.BranchCoverage),
            new(_before.Summary.MethodCoverage, _after.Summary.MethodCoverage)),
        .. DescribeAssemblies(),
    ];

    /// <summary>Describes each total that is lower than before, even if the difference is too small to be visible in the table.</summary>
    public IEnumerable<string> FindDrops() =>
        from total in new[]
        {
            (Name: "Line", Old: _before.Summary.Lines, Current: _after.Summary.Lines),
            (Name: "Branch", Old: _before.Summary.Branches, Current: _after.Summary.Branches),
            (Name: "Method", Old: _before.Summary.Methods, Current: _after.Summary.Methods),
        }
        where total.Current.IsLowerThan(total.Old)
        select $"{total.Name} coverage is lower than in main: {total.Current} instead of {total.Old}.";

    private IEnumerable<string> DescribeAssemblies()
    {
        var old = _before.Coverage.Assemblies.ToDictionary(static assembly => assembly.Name);
        var current = _after.Coverage.Assemblies.ToDictionary(static assembly => assembly.Name);
        return
            from name in old.Keys.Union(current.Keys).Order(StringComparer.Ordinal)
            let assembly = (Old: old.GetValueOrDefault(name), Current: current.GetValueOrDefault(name))
            let lines = new CoverageChange(assembly.Old?.Coverage, assembly.Current?.Coverage)
            let branches = new CoverageChange(assembly.Old?.BranchCoverage, assembly.Current?.BranchCoverage)
            let methods = new CoverageChange(assembly.Old?.MethodCoverage, assembly.Current?.MethodCoverage)
            where lines.HasChanged || branches.HasChanged || methods.HasChanged
            select Row(name, lines, branches, methods);
    }

    private static string Row(string name, CoverageChange lines, CoverageChange branches, CoverageChange methods) =>
        $"| {name} | {lines.Describe()} | {branches.Describe()} | {methods.Describe()} |";
}
