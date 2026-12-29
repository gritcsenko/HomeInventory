namespace HomeInventory.Scripts.Reports;

/// <summary>A color of an SVG image.</summary>
/// <param name="Hex">The color as #rrggbb.</param>
public readonly record struct Color(string Hex)
{
    public override string ToString() => Hex;
}
