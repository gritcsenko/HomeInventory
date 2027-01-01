namespace HomeInventory.Scripts.Reports;

/// <summary>The width and the height of an SVG image or of a part of it.</summary>
public readonly record struct Dimensions(double Width, double Height)
{
    public IEnumerable<(string Name, object Value)> ToAttributes() => [("width", Width), ("height", Height)];
}
