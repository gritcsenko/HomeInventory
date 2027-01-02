namespace HomeInventory.Scripts.Reports;

public sealed record Annotation(string Path, int StartLine, string AnnotationLevel, string Message)
{
    private const string _pathWithoutFile = ".github";
    private const string _exitCode = "Process completed with exit code";

    /// <summary>Tells whether the annotation is an error that says more than the exit code of the step.</summary>
    public bool IsCause => AnnotationLevel == "failure" && !Message.StartsWith(_exitCode, StringComparison.Ordinal);

    /// <summary>Describes the message with its location, if it belongs to a file.</summary>
    public string Describe() => Path == _pathWithoutFile ? Message : $"{Path}:{StartLine}: {Message}";
}
