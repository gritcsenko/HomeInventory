#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Text.Json;
using HomeInventory.Scripts.Reports;

// Arguments: the response of GET /repos/{owner}/{repo}/actions/workflows/{workflow}/runs, the output file.
var page = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[0]), GitHubJson.Default.WorkflowRunsPage)!;
await File.WriteAllTextAsync(args[1], new BuildHistory(page.WorkflowRuns).Draw().ToString());
