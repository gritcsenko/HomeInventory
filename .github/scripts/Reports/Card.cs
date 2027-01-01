using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>A box of the activity panel. The positions of its content start at its top left corner.</summary>
public sealed class Card(Position corner, Dimensions size)
{
    public const double CalendarWidth = ContributionCalendar.MaxWeeks * _dayStep;

    private const int _dayStep = 9;

    private readonly Position _corner = corner;
    private readonly Dimensions _size = size;

    public double Width => _size.Width;

    /// <summary>Draws the border and the title of the card, and then its content.</summary>
    public IEnumerable<XElement> Draw(string title, Position titlePosition, Color color, params IEnumerable<XElement> content) =>
    [
        Svg.Rectangle(_corner, _size).RoundCorners(5).NoFill().Stroke(Palette.Gray).StrokeOpacity(0.5),
        DrawText(title, titlePosition, 14, color),
        .. content,
    ];

    public XElement DrawText(string text, Position position, int size, Color color) => DrawText(text, position, size, color, TextAnchor.Start);

    /// <summary>Draws a text that ends at a position. The position starts at the top right corner of the card and grows to the left.</summary>
    public XElement DrawTextAtRight(string text, Position position, int size, Color color) => DrawText(text, position with { X = _size.Width - position.X }, size, color, TextAnchor.End);

    public XElement DrawRoundPicture(string picture, Position position, int size) =>
        Svg.Image(picture, Place(position), new(size, size)).ClipToCircle();

    /// <summary>
    /// Draws a square for each day, with a column for each week and a row for each day of the week.
    /// The accounts that contributed on a day share its square.
    /// </summary>
    public IEnumerable<XElement> DrawCalendar(ContributionCalendar calendar, Position position)
    {
        const double daySize = _dayStep - 1;
        return calendar.Days.SelectMany(day => DrawDay(day, new(position.X + (day.Week * _dayStep), position.Y + ((int)day.Date.DayOfWeek * _dayStep))));

        IEnumerable<XElement> DrawDay(ContributionDay day, Position corner)
        {
            if (day.Count == 0)
            {
                yield return DrawBar(corner, new(daySize, daySize), Palette.Gray, 0.15);
            }

            foreach (var (login, count) in day.Accounts)
            {
                var share = new Dimensions(daySize * count / day.Count, daySize);
                yield return DrawBar(corner, share, Palette.GetAccountColor(login), GetOpacity(day.Count));
                corner = corner with { X = corner.X + share.Width };
            }
        }

        static double GetOpacity(int contributions) => contributions switch
        {
            < 5 => 0.4,
            < 15 => 0.6,
            < 50 => 0.8,
            _ => 1,
        };
    }

    /// <summary>Draws the names of the months above their first squares in the top row.</summary>
    public IEnumerable<XElement> DrawMonths(ContributionCalendar calendar, Position position) =>
        calendar.FindMonthsToName().Select(day => DrawText($"{day.Date:MMM}", position with { X = position.X + (day.Week * _dayStep) }, 9, Palette.Text));

    /// <summary>Draws lines between the months, in the gaps between the squares.</summary>
    /// <param name="calendar">The calendar that has the squares.</param>
    /// <param name="position">The top left corner of the squares.</param>
    /// <param name="top">The vertical position where the lines end.</param>
    public IEnumerable<XElement> DrawMonthLines(ContributionCalendar calendar, Position position, double top)
    {
        const double halfGap = 0.5;
        var bottom = position.Y + (ContributionCalendar.DaysPerWeek * _dayStep) - 1;
        var lastWeek = calendar.Days.Last().Week;
        return calendar.FindStartsOfMonths().Select(day => Svg.Polyline(GoAroundSquares(day).Select(Place)).NoFill().Stroke(Palette.Gray).StrokeWidth(1));

        IEnumerable<Position> GoAroundSquares(ContributionDay firstDay)
        {
            var left = position.X + (firstDay.Week * _dayStep) - halfGap;
            if (firstDay.Week > 0)
            {
                yield return new(left, bottom);
            }

            if (firstDay.Date.DayOfWeek == DayOfWeek.Sunday)
            {
                yield return new(left, top);
                yield break;
            }

            var right = left + _dayStep;
            var above = position.Y + ((int)firstDay.Date.DayOfWeek * _dayStep) - halfGap;
            yield return new(left, above);
            yield return new(right, above);
            if (firstDay.Week < lastWeek)
            {
                yield return new(right, top);
            }
        }
    }

    public XElement DrawBar(Position position, Dimensions barSize, Color color, double opacity = 1) =>
        Svg.Rectangle(Place(position), barSize).RoundCorners(1).Fill(color).FillOpacity(opacity);

    public XElement DrawDot(Position position, Color color) => Svg.Circle(Place(position), 2).Fill(color);

    public XElement DrawLine(IEnumerable<Position> positions, Color color) =>
        Svg.Polyline(positions.Select(Place)).NoFill().Stroke(color).StrokeWidth(1.5).RoundJoins();

    public XElement DrawImage(XElement image, Position position) => Svg.Group(Place(position), image);

    private XElement DrawText(string text, Position position, int size, Color color, TextAnchor anchor) =>
        Svg.Text(text, Place(position)).FontSize(size).Fill(color).Anchor(anchor);

    private Position Place(Position position) => new(_corner.X + position.X, _corner.Y + position.Y);
}
