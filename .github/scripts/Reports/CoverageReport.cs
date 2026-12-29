namespace HomeInventory.Scripts.Reports;

/// <summary>The JsonSummary report of ReportGenerator.</summary>
public sealed record CoverageReport(CoverageSummary Summary, CoverageDetails Coverage);
