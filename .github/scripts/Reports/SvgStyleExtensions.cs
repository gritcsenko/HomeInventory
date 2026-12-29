using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>Adds styles to elements of SVG images. Each method returns the same element.</summary>
public static class SvgStyleExtensions
{
    extension(XElement element)
    {
        public XElement Fill(Color color) => element.With("fill", color);

        public XElement NoFill() => element.With("fill", "none");

        public XElement FillOpacity(double opacity) => element.With("fill-opacity", opacity);

        public XElement Stroke(Color color) => element.With("stroke", color);

        public XElement StrokeOpacity(double opacity) => element.With("stroke-opacity", opacity);

        public XElement StrokeWidth(double width) => element.With("stroke-width", width);

        /// <summary>Rounds the corners between the parts of a line.</summary>
        public XElement RoundJoins() => element.With("stroke-linejoin", "round");

        /// <summary>Rounds the corners of a rectangle.</summary>
        public XElement RoundCorners(double radius) => element.With("rx", radius);

        /// <summary>Shows only the largest circle that fits.</summary>
        public XElement ClipToCircle() => element.With("style", "clip-path: circle(50%)");

        public XElement SansSerif() => element.With("font-family", "sans-serif");

        public XElement FontSize(int size) => element.With("font-size", size);

        public XElement FontWeight(int weight) => element.With("font-weight", weight);

        public XElement Anchor(TextAnchor anchor) => element.With("text-anchor", anchor);

        private XElement With(string name, object value)
        {
            element.Add(new XAttribute(name, value));
            return element;
        }
    }
}
