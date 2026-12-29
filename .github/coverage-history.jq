# Draws the code coverage of builds as an SVG line chart, oldest first.
# Input: the root element of the Cobertura report of each build, one per line.
# $by: "build" for equal steps between up to 25 builds, "day" for the last build of each of the last 30 days.
# With "day", the last build before these 30 days gives the coverage at their start.

def one_decimal: . * 10 | round / 10;
def percent: . * 1000 | floor / 10;
def by_build:
  {
    step: 20,
    slots: 25,
    points: (to_entries | map(.value + {slot: .key})),
    ticks: (to_entries | map({slot: .key, label: (if .key % 6 == 0 then .value.time | strftime("%b %-d, %H:%M") else null end)}))
  };
def by_day:
  now as $now
  | {
      step: 21,
      slots: 30,
      points: (map(. + {slot: ([29 - (($now - .time) / 86400 | floor), 0] | max)}) | . + [last + {slot: 29}] | group_by(.slot) | map(last)),
      ticks: [range(30) | (29 - .) as $age | {slot: ., label: (if $age % 7 == 0 then $now - $age * 86400 | strftime("%b %-d") else null end)}]
    };

10 as $chart_top
| 80 as $chart_height
| 84 as $chart_x
| 13 as $label_height
| [inputs
    | capture("line-rate=\"(?<lines>[^\"]+)\" branch-rate=\"(?<branches>[^\"]+)\".* timestamp=\"(?<time>[^\"]+)\"")
    | map_values(tonumber)
    | {time, lines: (.lines | percent), branches: (.branches | percent)}]
| sort_by(.time)
| (if $by == "day" then by_day else by_build end) as {$step, $slots, points: $builds, $ticks}
| ($chart_x + ($slots - 1) * $step) as $chart_end
| ([$builds[] | .lines, .branches]) as $values
| ($values | max / 10 | ceil * 10) as $highest
| ([($values | min / 10 | floor * 10), $highest - 10] | min) as $lowest
| "Lines \($builds[-1].lines)%, branches \($builds[-1].branches)%" as $summary
| def x: $chart_x + .slot * $step;
  def y: $chart_top + ($highest - .) / ($highest - $lowest) * $chart_height | one_decimal;
  def text($x; $y; $anchor; $weight): "<text x=\"\($x)\" y=\"\($y)\" fill=\"#6e7781\" text-anchor=\"\($anchor)\" font-weight=\"\($weight)\">\(.)</text>";
  def mark:
    (y + 4) as $label_y
    | "<line x1=\"\($chart_x)\" y1=\"\(y)\" x2=\"\($chart_end)\" y2=\"\(y)\" stroke=\"#8c959f\" stroke-opacity=\"0.3\"/>",
      ("\(.)%" | text(32; $label_y; "end"; 400));
  def tick:
    x as $x
    | ($chart_top + $chart_height) as $y
    | "<line x1=\"\($x)\" y1=\"\($y)\" x2=\"\($x)\" y2=\"\($y + 4)\" stroke=\"#8c959f\"/>",
      (.label | values | text($x; $y + 24; "middle"; 400));
  def line(value; $color):
    map({x: x, y: (value | y)})
    | "<polyline points=\"\(map("\(.x),\(.y)") | join(" "))\" fill=\"none\" stroke=\"\($color)\" stroke-width=\"2\" stroke-linejoin=\"round\"/>",
      (first, last | "<circle cx=\"\(.x)\" cy=\"\(.y)\" r=\"4\" fill=\"\($color)\"/>");
  # Moves the labels of close values apart.
  def label_positions:
    {lines: (.lines | y + 4), branches: (.branches | y + 4)}
    | ((.lines + .branches) / 2) as $middle
    | if (.lines - .branches | fabs) >= $label_height then .
      elif .lines <= .branches then {lines: ($middle - $label_height / 2), branches: ($middle + $label_height / 2)}
      else {lines: ($middle + $label_height / 2), branches: ($middle - $label_height / 2)}
      end
    | map_values(one_decimal);
  "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"\($chart_end + 106)\" height=\"120\" font-family=\"sans-serif\" font-size=\"11\" role=\"img\" aria-label=\"\($summary)\">",
  "<title>\($summary)</title>",
  (range($lowest; $highest + 1; 10) | mark),
  ($ticks[] | tick),
  ("UTC" | text(32; $chart_top + $chart_height + 24; "end"; 400)),
  ($builds | line(.lines; "#2da44e")),
  ($builds | line(.branches; "#8250df")),
  ($builds[0]
    | label_positions as $y
    | ("\(.lines)%" | text($chart_x - 8; $y.lines; "end"; 600)),
      ("\(.branches)%" | text($chart_x - 8; $y.branches; "end"; 600))),
  ($builds[-1]
    | label_positions as $y
    | (x + 8) as $x
    | ("Lines \(.lines)%" | text($x; $y.lines; "start"; 600)),
      ("Branches \(.branches)%" | text($x; $y.branches; "start"; 600))),
  "</svg>"
