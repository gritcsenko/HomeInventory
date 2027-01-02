#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using HomeInventory.Scripts.Reports;

// Arguments: the name of the workflow, its failed jobs, a directory with the annotations (ID.json) and the log (ID.log) of each job, the output file.
var failed = new List<FailedJob>();
foreach (var job in await GitHubJson.Default.WorkflowJobArray.ReadFileAsync(args[1]))
{
    var annotations = await GitHubJson.Default.AnnotationArray.ReadFileAsync(Path.Combine(args[2], $"{job.Id}.json"));
    var log = await File.ReadAllLinesAsync(Path.Combine(args[2], $"{job.Id}.log"));
    failed.Add(new(job, annotations, new(log)));
}

await File.WriteAllLinesAsync(args[3], new FailureReport(args[0], failed).Describe());
