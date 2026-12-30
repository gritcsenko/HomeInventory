namespace HomeInventory.Scripts.Reports;

/// <summary>Compares several runs of the same tests on the same code. A test is flaky if it both failed and passed.</summary>
public sealed class TestRuns(IReadOnlyCollection<TestRun> runs)
{
    private readonly IReadOnlyCollection<TestRun> _runs = runs;

    public IEnumerable<string> FindFlaky() =>
        from test in FindFailed()
        where test.IsFlaky
        select test.Name;

    public IEnumerable<string> Describe()
    {
        var failed = FindFailed().ToArray();
        return
        [
            "## Repeated tests",
            "",
            .. failed is []
                ? [$"No test failed. Runs: {_runs.Count}."]
                : DescribeFailed(failed),
        ];
    }

    private static IEnumerable<string> DescribeFailed(IEnumerable<FailedTest> tests) =>
    [
        "| Test | Result | Failed in |",
        "|:---|:---|:---|",
        .. from test in tests
        let result = test.IsFlaky ? "Flaky" : "Always fails"
        select $"| {test.Name.Replace("|", @"\|", StringComparison.Ordinal)} | {result} | {string.Join(", ", test.Runs)} |",
    ];

    private IEnumerable<FailedTest> FindFailed() =>
        from run in _runs
        from outcome in run.Outcomes
        group (Run: run.Name, Outcome: outcome) by outcome.Name into test
        where test.Any(static x => x.Outcome.HasFailed)
        orderby test.Key
        select new FailedTest(
            test.Key,
            test.Any(static x => x.Outcome.HasPassed),
            test.Where(static x => x.Outcome.HasFailed).Select(static x => x.Run).Distinct());

    private sealed record FailedTest(string Name, bool IsFlaky, IEnumerable<string> Runs);
}
