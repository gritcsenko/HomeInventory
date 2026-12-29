#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using HomeInventory.Scripts.Reports;

// Arguments: the response of GET /repos/{owner}/{repo}/actions/workflows/{workflow}/runs, the output file.
var page = await GitHubJson.Default.WorkflowRunsPage.ReadFileAsync(args[0]);
await File.WriteAllTextAsync(args[1], new BuildHistory(page.WorkflowRuns).Draw().ToString());
