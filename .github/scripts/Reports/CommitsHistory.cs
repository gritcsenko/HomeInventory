namespace HomeInventory.Scripts.Reports;

public sealed record CommitsHistory(IReadOnlyCollection<Commit> Nodes);
