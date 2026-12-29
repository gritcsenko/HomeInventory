using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Draws the parts of the activity panel.</summary>
public static class Shapes
{
    public const string BotColor = "#8c959f";
    public const string MutedColor = "#6e7781";

    public static XElement Box(double x, double y, int width, int height) =>
        Svg.Element("rect", [("x", x), ("y", y), ("width", width), ("height", height), ("rx", 5), ("fill", "none"), ("stroke", "#8c959f"), ("stroke-opacity", 0.5)]);

    public static XElement Text(string text, double x, double y, int size, string color, string anchor = "start") =>
        Svg.Element("text", [("x", x), ("y", y), ("font-size", size), ("fill", color), ("text-anchor", anchor)], text);

    public static XElement Bar(double x, double y, double width, double height, string color, double opacity = 1) =>
        Svg.Element("rect", [("x", x), ("y", y), ("width", width), ("height", height), ("rx", 1), ("fill", color), ("fill-opacity", opacity)]);

    public static IEnumerable<XElement> Heatmap(IReadOnlyCollection<int> days, double x, double y, int step, string color)
    {
        var max = days.Max();
        return days.Select((count, index) => Bar(x + (index * step), y, step - 1, step - 1, color, count == 0 ? 0.15 : 0.35 + (0.65 * count / max)));
    }

    public static IEnumerable<XElement> Summary(double x, string color, string title, double current, double previous)
    {
        var change = (current - previous).RoundToHundredth();
        var (sign, arrow, trendColor) = change switch
        {
            > 0 => ("+", "↑ ", "#2da44e"),
            < 0 => ("", "↓ ", "#cf222e"),
            _ => ("", "", MutedColor),
        };
        var percent = previous == 0 ? "" : $" ({Math.Round(change / previous * 100, MidpointRounding.AwayFromZero)}%)";
        return
        [
            Box(x, 58, 266, 70),
            Text($"{current} {title}", x + 10, 82, 14, color),
            Text($"{sign}{change}{percent}", x + 10, 113, 12, MutedColor),
            Text($"{arrow}vs previous 30 days", x + 256, 113, 12, trendColor, "end"),
        ];
    }

    public static IEnumerable<XElement> OpenedAndClosed(double x, string title, IReadOnlyCollection<Contribution> opened, IReadOnlyCollection<Contribution> closed, string openedColor, string closedColor)
    {
        var max = opened.PerDay().Concat(closed.PerDay()).Max();
        return
        [
            Box(x, 138, 266, 120),
            Text(title, x + 10, 162, 14, closedColor),
            Text($"● Opened {opened.ThisMonth().Count}", x + 256, 154, 11, openedColor, "end"),
            Text($"● Closed {closed.ThisMonth().Count}", x + 256, 168, 11, closedColor, "end"),
            Text("● Bots", x + 256, 182, 11, BotColor, "end"),
            .. DailyBars(opened, x + 13, 4, max, openedColor),
            .. DailyBars(closed, x + 17, 3, max, closedColor),
        ];
    }

    /// <summary>Draws a bar for each day, with bots stacked on top of people.</summary>
    public static IEnumerable<XElement> DailyBars(IReadOnlyCollection<Contribution> contributions, double x, int width, int max, string color)
    {
        const double bottom = 257;
        const double height = 72;
        foreach (var (day, (people, bots)) in contributions.People().PerDay().Zip(contributions.Bots().PerDay()).Index())
        {
            var barX = x + (day * 8);
            var peopleHeight = (double)people / max * height;
            var botsHeight = (double)bots / max * height;
            if (people > 0)
            {
                yield return Bar(barX, bottom - peopleHeight, width, peopleHeight, color);
            }

            if (bots > 0)
            {
                yield return Bar(barX, bottom - peopleHeight - botsHeight, width, botsHeight, BotColor);
            }
        }
    }

    /// <summary>Draws up to four bars with their names and labels.</summary>
    public static IEnumerable<XElement> HorizontalBars(double x, string title, string color, IReadOnlyCollection<HorizontalBar> bars, int nameX = 10, int barX = 74)
    {
        const double y = 268.5;
        var barWidth = 198 - barX;
        var max = bars.Select(static bar => bar.Value).DefaultIfEmpty().Max();
        return
        [
            Box(x, y, 266, 110),
            Text(title, x + 10, y + 23.5, 14, color),
            .. bars.SelectMany((bar, index) => DrawRow(bar, y + 43.5 + (index * 17))),
        ];

        IEnumerable<XElement> DrawRow(HorizontalBar bar, double rowY) =>
        [
            Text(bar.Name, x + nameX, rowY, 11, MutedColor),
            Bar(x + barX, rowY - 8, barWidth, 8, bar.Color, 0.15),
            Bar(x + barX, rowY - 8, bar.Value / max * barWidth, 8, bar.Color),
            Text(bar.Label, x + 256, rowY, 11, MutedColor, "end"),
        ];
    }

    public static XElement Avatar(string picture, double x, double y) =>
        Svg.Element("image", [("x", x), ("y", y), ("width", 14), ("height", 14), ("style", "clip-path: circle(50%)"), ("href", picture)]);

    /// <summary>Draws the last 30 days of the five most active accounts in two rows of 15 days.</summary>
    public static IEnumerable<XElement> MostActive(double y, string title, string color, string heatmapColor, IEnumerable<Contribution> contributions) =>
    [
        Box(0.5, y, 813, 48),
        Text(title, 12, y + 29, 14, color),
        .. contributions
            .GroupBy(static c => c.User.Login)
            .LargestFirst()
            .Take(5)
            .SelectMany((account, index) =>
            {
                var x = (index * 130) + 160;
                var days = account.PerDay();
                return (IEnumerable<XElement>)
                [
                    Text(account.Key, x, y + 18, 11, color),
                    .. Heatmap([.. days.Take(15)], x, y + 24, 7, heatmapColor),
                    .. Heatmap([.. days.Skip(15)], x, y + 31, 7, heatmapColor),
                ];
            }),
    ];
}
