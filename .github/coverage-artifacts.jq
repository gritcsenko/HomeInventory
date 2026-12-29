# Finds the coverage reports of the first $count of the given commits that have one.
# Later reports of a commit come from the nightly builds and show the same coverage.
# Input: the pages of GET /repos/{owner}/{repo}/actions/artifacts.
# $commits: the commits of main, one per line, latest first.
# Output: the identifier of the artifact, the commit and the time of the report, one report per line.

([.[].artifacts[]
    | select(.expired | not)
    | select(.workflow_run | .head_branch == "main" and .head_repository_id == .repository_id)]
  | group_by(.workflow_run.head_sha)
  | map(min_by(.created_at) | {key: .workflow_run.head_sha, value: "\(.id) \(.workflow_run.head_sha) \(.created_at)"})
  | from_entries) as $artifacts
| limit($count; $commits | split("\n")[] | $artifacts[.] | values)
