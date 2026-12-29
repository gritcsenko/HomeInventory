namespace HomeInventory.Scripts.Reports;

public sealed record AccountActivity(string Login, IReadOnlyList<int> Days);
