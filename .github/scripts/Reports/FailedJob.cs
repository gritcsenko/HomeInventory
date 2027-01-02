namespace HomeInventory.Scripts.Reports;

/// <summary>A failed job with everything that tells why it failed.</summary>
public sealed record FailedJob(WorkflowJob Job, IReadOnlyCollection<Annotation> Annotations, JobLog Log);
