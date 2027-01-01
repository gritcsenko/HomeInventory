namespace HomeInventory.Scripts.Reports;

/// <summary>The outcome of one test in one run, with the value that a TRX report has.</summary>
public sealed record TestOutcome(string Name, string Value)
{
    public bool HasPassed => Value == "Passed";

    public bool HasFailed => Value == "Failed";
}
