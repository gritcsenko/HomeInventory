namespace HomeInventory.Scripts.Reports;

/// <summary>Places percents on a chart between the surrounding tens.</summary>
public sealed class PercentScale
{
    public const double Bottom = 90;

    private const double _top = 10;
    private const int _step = 10;

    private readonly double _highest;
    private readonly double _lowest;

    public PercentScale(IReadOnlyCollection<double> percents)
    {
        _highest = Math.Ceiling(percents.Max() / _step) * _step;
        _lowest = Math.Min(Math.Floor(percents.Min() / _step) * _step, _highest - _step);
    }

    public IEnumerable<double> Tens
    {
        get
        {
            for (var percent = _lowest; percent <= _highest; percent += _step)
            {
                yield return percent;
            }
        }
    }

    public double Y(double percent) => (_top + ((_highest - percent) / (_highest - _lowest) * (Bottom - _top))).RoundTo(10);
}
