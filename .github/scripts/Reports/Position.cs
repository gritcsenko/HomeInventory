namespace HomeInventory.Scripts.Reports;

/// <summary>A point of an SVG image. Y grows downwards.</summary>
public readonly record struct Position(double X, double Y)
{
    public IEnumerable<(string Name, object Value)> ToAttributes() => [("x", X), ("y", Y)];
}
