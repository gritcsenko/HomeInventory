# Finds the coverage reports of the first $count of the given commits that have one.
# Input: the pages of GET /repos/{owner}/{repo}/actions/artifacts.
# $commits: the commits of main, one per line, latest first.
# Output: the identifier of the artifact and the commit, one pair per line.

([.[].artifacts[]
    | select(.expired | not)
    | select(.workflow_run | .head_branch == "main" and .head_repository_id == .repository_id)]
  | group_by(.workflow_run.head_sha)
  | map(max_by(.created_at) | {key: .workflow_run.head_sha, value: .id})
  | from_entries) as $artifacts
| limit($count; $commits | split("\n")[] | select($artifacts[.]))
| "\($artifacts[.]) \(.)"
