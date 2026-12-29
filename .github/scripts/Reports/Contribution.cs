namespace HomeInventory.Scripts.Reports;

/// <summary>Something that an account did at a point in time.</summary>
public readonly record struct Contribution(Account User, DateTimeOffset Time);
