namespace HomeInventory.Scripts.Reports;

/// <summary>How many of the lines, branches or methods are covered.</summary>
public readonly record struct CoverageCount(int Covered, int Total)
{
    /// <summary>Compares the exact rates. Without anything to cover, neither rate is lower.</summary>
    public bool IsLowerThan(CoverageCount other) => (long)Covered * other.Total < (long)other.Covered * Total;

    /// <summary>Compares the exact rate with a limit. Without anything to cover, no limit is reached.</summary>
    public bool Reaches(int percent) => Total > 0 && !IsLowerThan(new(percent, 100));

    public override string ToString() => $"{Covered} of {Total}";
}
