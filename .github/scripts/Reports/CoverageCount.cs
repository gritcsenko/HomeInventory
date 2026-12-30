namespace HomeInventory.Scripts.Reports;

/// <summary>How many of the lines, branches or methods are covered.</summary>
public readonly record struct CoverageCount(int Covered, int Total)
{
    /// <summary>Compares the exact rates. Without anything to cover, neither rate is lower.</summary>
    public bool IsLowerThan(CoverageCount other) => (long)Covered * other.Total < (long)other.Covered * Total;

    public override string ToString() => $"{Covered} of {Total}";
}
