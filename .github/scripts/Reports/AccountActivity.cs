namespace HomeInventory.Scripts.Reports;

public sealed record AccountActivity(string Login, IReadOnlyCollection<int> Days);
