namespace HomeInventory.Scripts.Reports;

/// <summary>The JsonSummary report of ReportGenerator.</summary>
public sealed record CoverageReport(CoverageSummary Summary, CoverageDetails Coverage);

public sealed record CoverageSummary(double LineCoverage, double? BranchCoverage);

public sealed record CoverageDetails(IReadOnlyCollection<AssemblyCoverage> Assemblies);

/// <summary>The coverage of an assembly. An assembly without branches has no branch coverage.</summary>
public sealed record AssemblyCoverage(string Name, double? Coverage, double? BranchCoverage);
