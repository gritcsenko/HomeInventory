namespace HomeInventory.Scripts.Reports;

/// <summary>The colors that the images share. They are readable on light and dark backgrounds.</summary>
public static class Palette
{
    public static readonly Color Green = new("#2da44e");
    public static readonly Color Red = new("#cf222e");
    public static readonly Color Purple = new("#8250df");
    public static readonly Color Pink = new("#bf3989");
    public static readonly Color Orange = new("#ff7b39");
    public static readonly Color Gray = new("#8c959f");
    public static readonly Color Bots = Gray;
    public static readonly Color Text = new("#6e7781");

    /// <summary>Finds the color of an account. Accounts without a color of their own share one.</summary>
    public static Color GetAccountColor(string login) => login switch
    {
        "gritcsenko" => new("#318ae2"),
        "claude" => new("#c94d04"),
        "renovate[bot]" => new("#1ba690"),
        "Copilot" => new("#af258d"),
        _ => Gray,
    };
}
