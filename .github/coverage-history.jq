# Draws the code coverage of builds as an SVG line chart, oldest first.
# Input: the root element of the Cobertura report of each build, one per line.

def one_decimal: . * 10 | round / 10;
def percent: . * 1000 | floor / 10;

10 as $chart_top
| 80 as $chart_height
| 40 as $chart_x
| 20 as $build_step
| [inputs
    | capture("line-rate=\"(?<lines>[^\"]+)\" branch-rate=\"(?<branches>[^\"]+)\".* timestamp=\"(?<time>[^\"]+)\"")
    | map_values(tonumber)
    | {time, lines: (.lines | percent), branches: (.branches | percent)}]
| sort_by(.time) as $builds
| ([$builds[] | .lines, .branches]) as $values
| ($values | max / 10 | ceil * 10) as $highest
| ([($values | min / 10 | floor * 10), $highest - 10] | min) as $lowest
| "Lines \($builds[-1].lines)%, branches \($builds[-1].branches)%" as $summary
| def y: $chart_top + ($highest - .) / ($highest - $lowest) * $chart_height | one_decimal;
  def text($x; $y; $anchor): "<text x=\"\($x)\" y=\"\($y)\" fill=\"#6e7781\" text-anchor=\"\($anchor)\">\(.)</text>";
  def gridline:
    (y + 4) as $label_y
    | "<line x1=\"\($chart_x)\" y1=\"\(y)\" x2=\"530\" y2=\"\(y)\" stroke=\"#8c959f\" stroke-opacity=\"0.3\"/>",
      ("\(.)%" | text($chart_x - 8; $label_y; "end"));
  def line($color):
    to_entries
    | map({x: ($chart_x + .key * $build_step), y: (.value | y)})
    | "<polyline points=\"\(map("\(.x),\(.y)") | join(" "))\" fill=\"none\" stroke=\"\($color)\" stroke-width=\"2\" stroke-linejoin=\"round\"/>",
      (last | "<circle cx=\"\(.x)\" cy=\"\(.y)\" r=\"4\" fill=\"\($color)\"/>");
  def legend($x; $color; $label):
    "<circle cx=\"\($x)\" cy=\"111\" r=\"4\" fill=\"\($color)\"/>",
    ($label | text($x + 8; 115; "start"));
  "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"540\" height=\"122\" font-family=\"sans-serif\" font-size=\"11\" role=\"img\" aria-label=\"\($summary)\">",
  "<title>\($summary)</title>",
  ($lowest, $highest | gridline),
  ($builds | map(.lines) | line("#2da44e")),
  ($builds | map(.branches) | line("#8250df")),
  legend($chart_x + 4; "#2da44e"; "Lines \($builds[-1].lines)%"),
  legend($chart_x + 104; "#8250df"; "Branches \($builds[-1].branches)%"),
  "</svg>"
