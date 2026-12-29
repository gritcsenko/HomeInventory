namespace HomeInventory.Scripts.Reports;

public sealed record CoverageSummary(double LineCoverage, double? BranchCoverage, double? MethodCoverage);
