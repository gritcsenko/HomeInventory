namespace HomeInventory.Scripts.Reports;

/// <summary>The coverage of a class. A class without branches has no branch coverage.</summary>
public sealed record ClassCoverage(string Name, double? Coverage, double? BranchCoverage, double? MethodCoverage);
