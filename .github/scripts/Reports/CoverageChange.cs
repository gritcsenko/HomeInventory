namespace HomeInventory.Scripts.Reports;

/// <summary>The coverage in percent before and after a change. A value is missing if the code did not exist at that time.</summary>
public readonly record struct CoverageChange(double? Before, double? After)
{
    /// <summary>Tells whether the difference is visible with one decimal place.</summary>
    public bool HasChanged => Before.HasValue != After.HasValue || Difference is < 0 or > 0;

    private double? Difference => (After - Before)?.RoundTo(10);

    public string Describe() =>
        (Before, After) switch
        {
            (null, null) => "–",
            (null, { } current) => $"{current}% (new)",
            (not null, null) => "removed",
            (not null, { } current) => $"{current}% ({Difference:+0.#;-0.#;±0})",
        };
}
