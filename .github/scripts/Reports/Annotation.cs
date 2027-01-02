namespace HomeInventory.Scripts.Reports;

public sealed record Annotation(string Path, int StartLine, string AnnotationLevel, string Message);
