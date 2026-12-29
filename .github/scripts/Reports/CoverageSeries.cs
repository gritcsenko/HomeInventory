namespace HomeInventory.Scripts.Reports;

/// <summary>A line of the coverage chart.</summary>
public sealed record CoverageSeries(string Name, Color Color, Func<BuildCoverage, double> Percent);
