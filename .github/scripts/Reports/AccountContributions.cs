namespace HomeInventory.Scripts.Reports;

/// <summary>The number of contributions of an account on one day.</summary>
public sealed record AccountContributions(string Login, int Count);
