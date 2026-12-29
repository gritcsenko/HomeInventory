namespace HomeInventory.Scripts.Reports;

/// <summary>Places percents on a chart between the surrounding tens.</summary>
public sealed class PercentScale
{
    public const int Bottom = 90;

    private const int _top = 10;

    private readonly double _highest;
    private readonly double _lowest;

    public PercentScale(IReadOnlyCollection<double> percents)
    {
        _highest = Math.Ceiling(percents.Max() / 10) * 10;
        _lowest = Math.Min(Math.Floor(percents.Min() / 10) * 10, _highest - 10);
    }

    public IEnumerable<double> Tens
    {
        get
        {
            for (var percent = _lowest; percent <= _highest; percent += 10)
            {
                yield return percent;
            }
        }
    }

    public double Y(double percent) => (_top + ((_highest - percent) / (_highest - _lowest) * (Bottom - _top))).RoundToTenth();
}
