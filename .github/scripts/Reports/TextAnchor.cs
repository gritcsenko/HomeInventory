namespace HomeInventory.Scripts.Reports;

/// <summary>The part of a text that is at its position.</summary>
public sealed class TextAnchor
{
    public static readonly TextAnchor Start = new("start");
    public static readonly TextAnchor Middle = new("middle");
    public static readonly TextAnchor End = new("end");

    private readonly string _name;

    private TextAnchor(string name) => _name = name;

    public override string ToString() => _name;
}
