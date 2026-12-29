# Draws workflow runs as an SVG bar chart, oldest first.
# Input: the response of GET /repos/{owner}/{repo}/actions/workflows/{workflow}/runs.

def seconds: (.updated_at | fromdate) - (.run_started_at | fromdate);
def failed: .conclusion | IN("failure", "timed_out", "startup_failure");
def color:
  if .conclusion == "success" then "#2da44e"
  elif failed then "#cf222e"
  else "#8c959f"
  end;
def duration: "\(. / 60 | floor)m \(. % 60)s";

8 as $bar_width
| 10 as $bar_step
| 40 as $chart_height
| 250 as $width
| (.workflow_runs | reverse) as $runs
| ($runs | map(seconds) | max) as $longest
| ($runs | map(seconds) | add / length | round) as $average
| "\($runs | map(select(.conclusion == "success")) | length) of \($runs | length) passed, average \($average | duration)" as $summary
| "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"\($width)\" height=\"\($chart_height + 20)\" role=\"img\" aria-label=\"\($summary)\">",
  "<title>\($summary)</title>",
  ($runs | to_entries[]
    | (.value | seconds / $longest * $chart_height) as $height
    | "<rect x=\"\(.key * $bar_step)\" y=\"\($chart_height - $height)\" width=\"\($bar_width)\" height=\"\($height)\" fill=\"\(.value | color)\"><title>#\(.value.run_number): \(.value.conclusion), \(.value | seconds | duration)</title></rect>"),
  "<text x=\"0\" y=\"\($chart_height + 15)\" font-family=\"sans-serif\" font-size=\"11\" fill=\"#6e7781\">\($summary)</text>",
  "</svg>"
