namespace HomeInventory.Scripts.Reports;

/// <summary>Places values from zero to a maximum on a logarithmic scale. Adding 1 to each value puts zero at the start of the scale.</summary>
/// <param name="max">The value at the end of the scale.</param>
/// <param name="length">The distance between zero and the maximum.</param>
public sealed class LogScale(double max, double length)
{
    private static readonly IReadOnlyCollection<int> _marks = [1, 3, 10, 30, 100, 300, 1000];

    private readonly double _max = max;

    /// <summary>The distance between zero and the maximum.</summary>
    public double Length { get; } = length;

    /// <summary>The values after zero to mark, at almost equal distances from each other.</summary>
    public IEnumerable<int> Marks => _marks.Where(mark => mark <= _max);

    public double GetDistance(double value) => value == 0 ? 0 : Math.Log2(1 + value) / Math.Log2(1 + _max) * Length;
}
