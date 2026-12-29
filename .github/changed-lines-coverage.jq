# Shows how many of the changed lines are covered by unit tests, as Markdown.
# $diff: the output of git diff --unified=0.
# $lcov: the LCOV report of Coverlet.
# $root: the directory of the repository in the paths of $lcov, with a slash at the end.

def changed_lines:
  reduce (split("\n")[]) as $line ({lines: {}};
    if $line | startswith("+++ b/") then .path = ($line | ltrimstr("+++ b/") | rtrimstr("\t"))
    elif $line | startswith("@@ ") then
      ($line | capture("\\+(?<start>\\d+)(,(?<count>\\d+))?") | {start: (.start | tonumber), count: (.count // "1" | tonumber)}) as $hunk
      | .lines[.path] += [range($hunk.start; $hunk.start + $hunk.count)]
    else .
    end)
  | .lines;

def hits:
  reduce (split("\n")[]) as $line ({lines: {}};
    if $line | startswith("SF:") then .path = ($line | ltrimstr("SF:") | ltrimstr($root))
    elif $line | startswith("DA:") then
      ($line | ltrimstr("DA:") | split(",")) as [$number, $hits]
      | .lines[.path][$number] = ($hits | tonumber)
    else .
    end)
  | .lines;

def ranges:
  reduce .[] as $line ([];
    if length > 0 and .[-1].end == $line - 1 then .[-1].end = $line
    else . + [{start: $line, end: $line}]
    end)
  | map(if .start == .end then "\(.start)" else "\(.start)–\(.end)" end)
  | join(", ");

($lcov | hits) as $hits
| [$diff
    | changed_lines
    | to_entries[]
    | .key as $path
    | .value[]
    | {path: $path, line: ., hits: $hits[$path]["\(.)"]}
    | select(.hits)] as $measured
| ($measured | map(select(.hits > 0)) | length) as $covered
| ($measured | map(select(.hits == 0))) as $uncovered
| "## Changed lines",
  "",
  if $measured == [] then "No changed lines are measured by the unit tests."
  else "\($covered) of \($measured | length) changed lines are covered (\($covered / ($measured | length) * 1000 | floor / 10)%)."
  end,
  if $uncovered == [] then empty
  else
    "",
    "| File | Lines not covered |",
    "|:---|:---|",
    ($uncovered | group_by(.path)[] | "| \(.[0].path) | \(map(.line) | ranges) |")
  end
