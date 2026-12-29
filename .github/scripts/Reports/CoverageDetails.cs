namespace HomeInventory.Scripts.Reports;

public sealed record CoverageDetails(IReadOnlyCollection<AssemblyCoverage> Assemblies);
