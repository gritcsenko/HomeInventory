namespace HomeInventory.Scripts.Reports;

/// <summary>The name of the horizontal axis of a coverage chart, and the position where it ends.</summary>
public readonly record struct CoverageAxis(string Name, double Right);
