namespace HomeInventory.Scripts.Reports;

/// <summary>Places percents on a logarithmic scale that starts at the highest percent and goes down to the ten below the lowest one.</summary>
public sealed class PercentScale
{
    public const double Top = 10;
    public const double Bottom = 90;

    private const int _ten = 10;
    private const double _smallestGap = 11;

    private static readonly IReadOnlyCollection<int> _roundSteps = [_ten, 5, 1];

    private readonly double _highest;
    private readonly double _lowest;
    private readonly LogScale _scale;

    public PercentScale(IReadOnlyCollection<double> percents)
    {
        _highest = percents.Max();
        _lowest = Math.Min(Math.Floor(percents.Min() / _ten) * _ten, (Math.Ceiling(_highest / _ten) - 1) * _ten);
        _scale = new(_highest - _lowest, Bottom - Top);
        Marks = [.. ChooseMarks().OrderDescending()];
    }

    /// <summary>The percents to mark: the highest one, the lowest one, and the roundest ones that have room for their numbers between them.</summary>
    public IReadOnlyCollection<double> Marks { get; }

    public double Y(double percent) => (Top + _scale.GetDistance(_highest - percent)).RoundTo(10);

    private HashSet<double> ChooseMarks()
    {
        HashSet<double> marks = [_highest, _lowest];
        foreach (var percent in _roundSteps.SelectMany(GetMultiples))
        {
            if (marks.All(mark => Math.Abs(Y(mark) - Y(percent)) >= _smallestGap))
            {
                marks.Add(percent);
            }
        }

        return marks;
    }

    private IEnumerable<double> GetMultiples(int step)
    {
        for (var percent = Math.Floor(_highest / step) * step; percent > _lowest; percent -= step)
        {
            yield return percent;
        }
    }
}
