# Draws the activity of the repository in the last 30 days as an SVG panel.
# $issues: the pages of GET /repos/{owner}/{repo}/issues, which also returns pull requests.
# $open_issues: the same for all open issues.
# $activity: the pages of GET /repos/{owner}/{repo}/activity.
# $coverage: the JsonSummary report of ReportGenerator.
# $coverage_chart: the output of coverage-history.jq for the last 30 days.
# $commits: the pages of commits.graphql, with the commits of the last 30 days.
# $avatars: an object with the login of each author and their picture as a data URI.
# $issues and $activity need at least 60 days of data, to compare with the 30 days before.

def bot_color: "#8c959f";
def muted_color: "#6e7781";

def age: (now - fromdate) / 86400 | floor;
def this_month: map(select(.age < 30));
def month_before: map(select(.age >= 30 and .age < 60));
def per_day: map(.age) as $ages | [range(29; -1; -1) as $day | $ages | map(select(. == $day)) | length];
def people: map(select(.user.type != "Bot"));
def bots: map(select(.user.type == "Bot"));
def median: sort | .[length / 2 | floor];
def two_decimals: . * 100 | round / 100;
def ratio($opened; $closed): if $closed == 0 then 0 else $opened / $closed | two_decimals end;
def duration:
  (. / 60 | round) as $minutes
  | if $minutes < 60 then "\($minutes)m"
    elif $minutes < 1440 then "\($minutes / 60 | floor)h \($minutes % 60)m"
    else "\($minutes / 1440 | floor)d \($minutes % 1440 / 60 | floor)h"
    end;

def box($x; $y; $width; $height):
  "<rect x=\"\($x)\" y=\"\($y)\" width=\"\($width)\" height=\"\($height)\" rx=\"5\" fill=\"none\" stroke=\"#8c959f\" stroke-opacity=\"0.5\"/>";
def bar($x; $y; $width; $height; $color; $opacity):
  "<rect x=\"\($x)\" y=\"\($y)\" width=\"\($width)\" height=\"\($height)\" rx=\"1\" fill=\"\($color)\" fill-opacity=\"\($opacity)\"/>";
def text($x; $y; $size; $color; $anchor):
  "<text x=\"\($x)\" y=\"\($y)\" font-size=\"\($size)\" fill=\"\($color)\" text-anchor=\"\($anchor)\">\(@html)</text>";
def heatmap($x; $y; $step; $color):
  max as $max
  | to_entries[]
  | bar($x + .key * $step; $y; $step - 1; $step - 1; $color; if .value == 0 then 0.15 else 0.35 + 0.65 * .value / $max end);

# Bots are stacked on top of people.
def daily_bars($x; $width; $max; $color):
  [(people | per_day), (bots | per_day)]
  | transpose
  | to_entries[]
  | select(.value | add > 0)
  | ($x + .key * 8) as $bar_x
  | (.value | map(. / $max * 72)) as [$people_height, $bots_height]
  | (select($people_height > 0) | bar($bar_x; 257 - $people_height; $width; $people_height; $color; 1)),
    (select($bots_height > 0) | bar($bar_x; 257 - $people_height - $bots_height; $width; $bots_height; bot_color; 1));

def summary($x; $color; $title; $current; $previous):
  ($current - $previous | two_decimals) as $change
  | (if $change > 0 then {sign: "+", arrow: "↑ ", color: "#2da44e"}
     elif $change < 0 then {sign: "", arrow: "↓ ", color: "#cf222e"}
     else {sign: "", arrow: "", color: muted_color}
     end) as $trend
  | (if $previous == 0 then "" else " (\($change / $previous * 100 | round)%)" end) as $percent
  | box($x; 58; 266; 70),
    ("\($current) \($title)" | text($x + 10; 82; 14; $color; "start")),
    ("\($trend.sign)\($change)\($percent)" | text($x + 10; 113; 12; muted_color; "start")),
    ("\($trend.arrow)vs previous 30 days" | text($x + 256; 113; 12; $trend.color; "end"));

def opened_and_closed($x; $title; $opened; $closed; $opened_color; $closed_color):
  ([$opened, $closed | per_day[]] | max) as $max
  | box($x; 138; 266; 120),
    ($title | text($x + 10; 162; 14; $closed_color; "start")),
    ("● Opened \($opened | this_month | length)" | text($x + 256; 154; 11; $opened_color; "end")),
    ("● Closed \($closed | this_month | length)" | text($x + 256; 168; 11; $closed_color; "end")),
    ("● Bots" | text($x + 256; 182; 11; bot_color; "end")),
    ($opened | daily_bars($x + 13; 4; $max; $opened_color)),
    ($closed | daily_bars($x + 17; 3; $max; $closed_color));

# Input: up to four items with a name, a value, a label for the value and the color of the bar.
def horizontal_bars($x; $y; $height; $name_x; $bar_x; $title; $color; $max):
  (198 - $bar_x) as $bar_width
  | box($x; $y; 266; $height),
  ($title | text($x + 10; $y + 23.5; 14; $color; "start")),
  (to_entries[]
    | ($y + 43.5 + .key * 17) as $row_y
    | (.value.name | text($x + $name_x; $row_y; 11; muted_color; "start")),
      bar($x + $bar_x; $row_y - 8; $bar_width; 8; .value.color; 0.15),
      bar($x + $bar_x; $row_y - 8; .value.value / $max * $bar_width; 8; .value.color; 1),
      (.value.label | text($x + 256; $row_y; 11; muted_color; "end")));

def most_active($y; $title; $color; $heatmap_color):
  (group_by(.user.login)
    | sort_by(-length)[:3]
    | map({login: .[0].user.login, days: per_day})) as $accounts
  | box(0.5; $y; 540; 48),
    ($title | text(12; $y + 29; 14; $color; "start")),
    ($accounts
      | to_entries[]
      | (.key * 130 + 160) as $x
      | (.value.login | text($x; $y + 18; 11; $color; "start")),
        (.value.days | .[:15] | heatmap($x; $y + 24; 7; $heatmap_color)),
        (.value.days | .[15:] | heatmap($x; $y + 31; 7; $heatmap_color)));

def top_committers($committers):
  ($committers | horizontal_bars(547.5; 388.5; 106; 28; 112; "Top Committers"; "#3f7d3a"; map(.value) | max)),
  ($committers
    | to_entries[]
    | select(.value.avatar)
    | "<image x=\"557.5\" y=\"\(421 + .key * 17)\" width=\"14\" height=\"14\" style=\"clip-path: circle(50%)\" href=\"\(.value.avatar)\"/>");

def opened: map({user, age: (.created_at | age)});
def closed: map(select(.closed_at) | {user, age: (.closed_at | age)});

($issues[0] | add) as $items
| ($items | map(select(has("pull_request") | not))) as $only_issues
| ($items | map(select(has("pull_request")))) as $pull_requests
| ($activity[0]
    | add
    | map(select(.activity_type | IN("push", "force_push", "pr_merge", "merge_queue_merge")) | {user: .actor, age: (.timestamp | age)})) as $pushes
| ($items | opened + $pushes | this_month) as $contributions
| ($coverage[0].summary
    | [{name: "Lines", value: .linecoverage}, {name: "Branches", value: .branchcoverage}]
    | map(. + {label: "\(.value)%", color: "#2da44e"})) as $coverage_bars
| ($open_issues[0]
    | add
    | map(select(has("pull_request") | not) | .type.name // "No type")
    | group_by(.)
    | sort_by(-length)[:4]
    | map({name: .[0], value: length, label: "\(length)", color: "#4078c0"})) as $type_bars
| ($pull_requests
    | map(select(.pull_request.merged_at)
      | {user, age: (.pull_request.merged_at | age), value: ((.pull_request.merged_at | fromdate) - (.created_at | fromdate))})
    | this_month
    | [{name: "People", color: "#8250df", times: (people | map(.value))}, {name: "Bots", color: bot_color, times: (bots | map(.value))}]
    | map(select(.times != []) | . + {value: (.times | median)} | . + {label: (.value | duration)})) as $merge_bars
| ([$commits[0][].data.repository.defaultBranchRef.target.history.nodes[]
      | select(.parents.totalCount < 2)
      | .authors.nodes[]
      | .user.login // .name]
    | group_by(.)
    | sort_by(-length)[:4]
    | map({name: .[0], value: length, label: "\(length)", color: "#2da44e", avatar: $avatars[0][.[0]]})) as $committers
| "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"814\" height=\"665\" font-family=\"sans-serif\" font-weight=\"600\" role=\"img\">",
  "<title>Repository activity in the last 30 days</title>",
  box(0.5; 0.5; 813; 48),
  ("\($contributions | length) Contributions in the Last 30 Days" | text(12; 30; 14; "#e5399b"; "start")),
  ($contributions | per_day | heatmap(530; 20; 9; "#e5399b")),
  summary(0.5; "#4078c0"; "Opened/Closed Issue Ratio";
    ratio($only_issues | opened | this_month | length; $only_issues | closed | this_month | length);
    ratio($only_issues | opened | month_before | length; $only_issues | closed | month_before | length)),
  summary(274.5; "#8250df"; "Pull Requests Opened";
    $pull_requests | opened | this_month | length;
    $pull_requests | opened | month_before | length),
  summary(547.5; "#d1453b"; "Pushes"; $pushes | this_month | length; $pushes | month_before | length),
  opened_and_closed(0.5; "Issues"; $only_issues | opened; $only_issues | closed; "#54aeff"; "#4078c0"),
  opened_and_closed(274.5; "Pull Requests"; $pull_requests | opened; $pull_requests | closed; "#d65cff"; "#8250df"),
  box(547.5; 138; 266; 120),
  ("Pushes" | text(557.5; 162; 14; "#d1453b"; "start")),
  ("● People \($pushes | this_month | people | length)" | text(803.5; 154; 11; "#ff7b39"; "end")),
  ("● Bots \($pushes | this_month | bots | length)" | text(803.5; 168; 11; bot_color; "end")),
  ($pushes | (per_day | max) as $max | daily_bars(560.5; 7; $max; "#ff7b39")),
  ($coverage_bars | horizontal_bars(0.5; 268.5; 110; 10; 74; "Test Coverage"; "#3f7d3a"; 100)),
  ($type_bars | horizontal_bars(274.5; 268.5; 110; 10; 74; "Open Issues by Type"; "#4078c0"; map(.value) | max)),
  ($merge_bars | horizontal_bars(547.5; 268.5; 110; 10; 74; "Median Time to Merge"; "#8250df"; map(.value) | max)),
  ($contributions | people | most_active(388.5; "Top Contributors"; "#3f7d3a"; "#2da44e")),
  ($contributions | bots | most_active(446.5; "Bots"; muted_color; bot_color)),
  top_committers($committers),
  box(0.5; 504.5; 813; 160),
  ("Code Coverage in the Last 30 Days" | text(12; 528; 14; "#3f7d3a"; "start")),
  "<g transform=\"translate(5 537)\">\($coverage_chart)</g>",
  "</svg>"
