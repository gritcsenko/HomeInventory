# Draws the activity of the repository in the last 30 days as an SVG panel.
# $issues: the pages of GET /repos/{owner}/{repo}/issues, which also returns pull requests.
# $activity: the pages of GET /repos/{owner}/{repo}/activity.
# Both need at least 60 days of data, to compare with the 30 days before.

def age: (now - fromdate) / 86400 | floor;
def this_month: map(select(. < 30)) | length;
def month_before: map(select(. >= 30 and . < 60)) | length;
def per_day: . as $ages | [range(29; -1; -1) as $day | $ages | map(select(. == $day)) | length];
def two_decimals: . * 100 | round / 100;
def ratio($opened; $closed): if $closed == 0 then 0 else $opened / $closed | two_decimals end;

def box($x; $y; $width; $height):
  "<rect x=\"\($x)\" y=\"\($y)\" width=\"\($width)\" height=\"\($height)\" rx=\"5\" fill=\"none\" stroke=\"#8c959f\" stroke-opacity=\"0.5\"/>";
def text($x; $y; $size; $color; $anchor):
  "<text x=\"\($x)\" y=\"\($y)\" font-size=\"\($size)\" fill=\"\($color)\" text-anchor=\"\($anchor)\">\(@html)</text>";
def heatmap($x; $y; $step; $color):
  max as $max
  | to_entries[]
  | (if .value == 0 then 0.15 else 0.35 + 0.65 * .value / $max end) as $opacity
  | "<rect x=\"\($x + .key * $step)\" y=\"\($y)\" width=\"\($step - 1)\" height=\"\($step - 1)\" rx=\"1\" fill=\"\($color)\" fill-opacity=\"\($opacity)\"/>";
def bars($x; $width; $max; $color):
  to_entries[]
  | select(.value > 0)
  | (.value / $max * 72) as $height
  | "<rect x=\"\($x + .key * 8)\" y=\"\(257 - $height)\" width=\"\($width)\" height=\"\($height)\" fill=\"\($color)\"/>";

def summary($x; $color; $title; $current; $previous):
  ($current - $previous | two_decimals) as $change
  | (if $change > 0 then {sign: "+", arrow: "↑ ", color: "#2da44e"}
     elif $change < 0 then {sign: "", arrow: "↓ ", color: "#cf222e"}
     else {sign: "", arrow: "", color: "#6e7781"}
     end) as $trend
  | (if $previous == 0 then "" else " (\($change / $previous * 100 | round)%)" end) as $percent
  | box($x; 58; 266; 70),
    ("\($current) \($title)" | text($x + 10; 82; 14; $color; "start")),
    ("\($trend.sign)\($change)\($percent)" | text($x + 10; 113; 12; "#6e7781"; "start")),
    ("\($trend.arrow)vs previous 30 days" | text($x + 256; 113; 12; $trend.color; "end"));
def opened_and_closed($x; $title; $opened; $closed; $opened_color; $closed_color):
  ($opened | per_day) as $opened_days
  | ($closed | per_day) as $closed_days
  | ($opened_days + $closed_days | max) as $max
  | box($x; 138; 266; 120),
    ($title | text($x + 10; 162; 14; $closed_color; "start")),
    ("● Opened \($opened | this_month)" | text($x + 256; 158; 12; $opened_color; "end")),
    ("● Closed \($closed | this_month)" | text($x + 256; 174; 12; $closed_color; "end")),
    ($opened_days | bars($x + 13; 4; $max; $opened_color)),
    ($closed_days | bars($x + 17; 3; $max; $closed_color));

def most_active($y; $title; $color; $heatmap_color):
  (group_by(.user.login)
    | sort_by(-length)[:4]
    | map({login: .[0].user.login, days: (map(.age) | per_day)})) as $accounts
  | box(0.5; $y; 813; 48),
    ($title | text(12; $y + 29; 14; $color; "start")),
    ($accounts
      | to_entries[]
      | (.key * 165 + 160) as $x
      | (.value.login | text($x; $y + 18; 11; $color; "start")),
        (.value.days | .[:15] | heatmap($x; $y + 24; 7; $heatmap_color)),
        (.value.days | .[15:] | heatmap($x; $y + 31; 7; $heatmap_color)));

def opened: map(.created_at | age);
def closed: map(.closed_at | values | age);

($issues[0] | add | map(select(has("pull_request") | not))) as $only_issues
| ($issues[0] | add | map(select(has("pull_request")))) as $pull_requests
| ($activity[0] | add | map(select(.activity_type | IN("push", "force_push", "pr_merge", "merge_queue_merge")))) as $pushes
| ($pushes | map(.timestamp | age)) as $push_ages
| ($issues[0] | add | map({user, age: (.created_at | age)})) as $opened_items
| ($opened_items + ($pushes | map({user: .actor, age: (.timestamp | age)})) | map(select(.age < 30))) as $contributions
| "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"814\" height=\"375\" font-family=\"sans-serif\" font-weight=\"600\" role=\"img\">",
  "<title>Repository activity in the last 30 days</title>",
  box(0.5; 0.5; 813; 48),
  ("\($contributions | length) Contributions in the Last 30 Days" | text(12; 30; 14; "#e5399b"; "start")),
  ($contributions | map(.age) | per_day | heatmap(530; 20; 9; "#e5399b")),
  summary(0.5; "#4078c0"; "Opened/Closed Issue Ratio";
    ratio($only_issues | opened | this_month; $only_issues | closed | this_month);
    ratio($only_issues | opened | month_before; $only_issues | closed | month_before)),
  summary(274.5; "#8250df"; "Pull Requests Opened"; $pull_requests | opened | this_month; $pull_requests | opened | month_before),
  summary(547.5; "#d1453b"; "Pushes"; $push_ages | this_month; $push_ages | month_before),
  opened_and_closed(0.5; "Issues"; $only_issues | opened; $only_issues | closed; "#54aeff"; "#4078c0"),
  opened_and_closed(274.5; "Pull Requests"; $pull_requests | opened; $pull_requests | closed; "#d65cff"; "#8250df"),
  box(547.5; 138; 266; 120),
  ("Pushes" | text(557.5; 162; 14; "#d1453b"; "start")),
  ($push_ages | per_day | max as $max | bars(560.5; 7; $max; "#ff7b39")),
  ($contributions | map(select(.user.type != "Bot")) | most_active(268.5; "Top Contributors"; "#3f7d3a"; "#2da44e")),
  ($contributions | map(select(.user.type == "Bot")) | most_active(326.5; "Bots"; "#6e7781"; "#8c959f")),
  "</svg>"
