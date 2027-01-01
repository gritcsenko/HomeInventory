namespace HomeInventory.Scripts.Reports;

/// <summary>The coverage of an assembly. An assembly without branches has no branch coverage.</summary>
public sealed record AssemblyCoverage(string Name, double? Coverage, double? BranchCoverage, double? MethodCoverage, IReadOnlyCollection<ClassCoverage> ClassesInAssembly);
