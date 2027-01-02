namespace HomeInventory.Scripts.Reports;

/// <summary>A failed job with everything that tells why it failed.</summary>
public sealed record FailedJob(WorkflowJob Job, IReadOnlyCollection<Annotation> Annotations, JobLog Log)
{
    /// <summary>Finds the failed tests of all failed steps.</summary>
    public IEnumerable<IEnumerable<string>> FindFailedTests() =>
        Job.FailedSteps.SelectMany(step => Log.ReadOutput(step).FindFailedTests());

    /// <summary>Finds the errors that GitHub shows for the job, by file and line.</summary>
    public IEnumerable<string> FindErrors() =>
        from annotation in Annotations
        where annotation.IsCause
        orderby annotation.Path, annotation.StartLine
        select annotation.Describe();
}
