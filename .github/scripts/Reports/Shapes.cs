using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the basic shapes of the activity panel.</summary>
public static class Shapes
{
    public static XElement Box(double x, double y, int width, int height) =>
        Svg.Element("rect", [("x", x), ("y", y), ("width", width), ("height", height), ("rx", 5), ("fill", "none"), ("stroke", Palette.Gray), ("stroke-opacity", 0.5)]);

    public static XElement Text(string text, double x, double y, int size, string color) => Text(text, x, y, size, color, "start");

    public static XElement TextToLeft(string text, double x, double y, int size, string color) => Text(text, x, y, size, color, "end");

    public static XElement Bar(double x, double y, double width, double height, string color, double opacity = 1) =>
        Svg.Element("rect", [("x", x), ("y", y), ("width", width), ("height", height), ("rx", 1), ("fill", color), ("fill-opacity", opacity)]);

    public static XElement RoundPicture(string picture, double x, double y, int size) =>
        Svg.Element("image", [("x", x), ("y", y), ("width", size), ("height", size), ("style", "clip-path: circle(50%)"), ("href", picture)]);

    /// <summary>Draws a square for each number. The largest number has the strongest color.</summary>
    public static IEnumerable<XElement> Heatmap(IEnumerable<int> numbers, double x, double y, int step, string color)
    {
        int[] squares = [.. numbers];
        var max = squares.Max();
        return squares.Select((number, index) => Bar(x + (index * step), y, step - 1, step - 1, color, number == 0 ? 0.15 : 0.35 + (0.65 * number / max)));
    }

    private static XElement Text(string text, double x, double y, int size, string color, string anchor) =>
        Svg.Element("text", [("x", x), ("y", y), ("font-size", size), ("fill", color), ("text-anchor", anchor)], text);
}
