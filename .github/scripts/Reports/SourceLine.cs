namespace HomeInventory.Scripts.Reports;

/// <summary>A line of a file. The path starts at the directory of the repository.</summary>
public readonly record struct SourceLine(string Path, int Number);
