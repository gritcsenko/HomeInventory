namespace HomeInventory.Scripts.Reports;

public sealed record CoverageSummary(
    DateTimeOffset GeneratedOn,
    string Parser,
    int Assemblies,
    int Classes,
    int Files,
    int CoveredLines,
    int UncoveredLines,
    int CoverableLines,
    int TotalLines,
    double LineCoverage,
    int CoveredBranches,
    int TotalBranches,
    double? BranchCoverage,
    int CoveredMethods,
    int TotalMethods,
    double? MethodCoverage)
{
    public CoverageCount Lines => new(CoveredLines, CoverableLines);

    public CoverageCount Branches => new(CoveredBranches, TotalBranches);

    public CoverageCount Methods => new(CoveredMethods, TotalMethods);
}
