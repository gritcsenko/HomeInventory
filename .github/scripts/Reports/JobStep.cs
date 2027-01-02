namespace HomeInventory.Scripts.Reports;

public sealed record JobStep(string Name, string? Conclusion, DateTimeOffset? StartedAt, DateTimeOffset? CompletedAt);
