# Compares the code coverage of a pull request with main as a Markdown table.
# $before, $after: the JsonSummary reports of ReportGenerator.
# $base_sha: the commit of main that $before belongs to.

def change($before; $after):
  ($after - $before) * 10 | round / 10
  | if . > 0 then "+\(.)" elif . == 0 then "±0" else "\(.)" end;
def cell($before; $after):
  if $before == null and $after == null then "–"
  elif $before == null then "\($after)% (new)"
  elif $after == null then "removed"
  else "\($after)% (\(change($before; $after)))"
  end;
def by_name: .coverage.assemblies | map({key: .name, value: {coverage, branchcoverage}}) | from_entries;

$before[0].summary as $old
| $after[0].summary as $new
| ($before[0] | by_name) as $old_assemblies
| ($after[0] | by_name) as $new_assemblies
| "## Coverage changes",
  "",
  "Compared with \($base_sha).",
  "",
  "| Assembly | Lines | Branches |",
  "|:---|---:|---:|",
  "| **Total** | \(cell($old.linecoverage; $new.linecoverage)) | \(cell($old.branchcoverage; $new.branchcoverage)) |",
  ($old_assemblies + $new_assemblies
    | keys[]
    | select($old_assemblies[.] != $new_assemblies[.])
    | "| \(.) | \(cell($old_assemblies[.].coverage; $new_assemblies[.].coverage)) | \(cell($old_assemblies[.].branchcoverage; $new_assemblies[.].branchcoverage)) |")
