namespace HomeInventory.Scripts.Reports;

/// <summary>A value of the last 30 days and the same value of the 30 days before.</summary>
public sealed record Comparison(int Current, int Before)
{
    public int Change => Current - Before;

    /// <summary>The change in percent of the value before. There is none if the value before is zero.</summary>
    public double? ChangeInPercent => Before == 0 ? null : ((double)Change / Before).ToPercent(MidpointRounding.AwayFromZero);
}
