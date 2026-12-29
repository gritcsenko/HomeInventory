namespace HomeInventory.Scripts.Reports;

/// <summary>The coverage in percent before and after a change. A value is missing if the code did not exist at that time.</summary>
public readonly record struct CoverageChange(double? Before, double? After)
{
    public string Describe() =>
        (Before, After) switch
        {
            (null, null) => "–",
            (null, { } current) => $"{current}% (new)",
            (not null, null) => "removed",
            ({ } old, { } current) => $"{current}% ({(current - old).RoundTo(10):+0.#;-0.#;±0})",
        };
}
