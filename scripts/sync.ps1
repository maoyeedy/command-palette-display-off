$ErrorActionPreference = 'Stop'
$current = (git branch --show-current).Trim()
if ($current -ne 'master') { git checkout master 2>$null; "switched: $current -> master" }
git pull --ff-only origin master 2>&1 | Where-Object { $_ -notmatch 'Already up to date' } | ForEach-Object { "pulled: $_" }
git fetch --prune origin 2>$null
$deleted = 0
foreach ($branch in @(git for-each-ref --format='%(refname:short)' refs/heads | Where-Object { $_ -ne 'master' })) {
    $prState = gh pr list --head "$branch" --state all --json state --jq '.[0].state' 2>$null
    $hasOpenPR = $prState -eq 'OPEN'
    $hasRemote = [bool](git ls-remote --heads origin "$branch" 2>$null)
    if ($prState -eq 'MERGED') {
        if ($hasRemote) { git push origin --delete "$branch" 2>$null; "deleted remote: $branch (PR merged)" }
        git branch -D "$branch" 2>$null
        "deleted local: $branch"
        $deleted++
    } elseif (-not $hasRemote -and -not $hasOpenPR) {
        git branch -D "$branch" 2>$null
        "deleted local: $branch (remote gone, no PR)"
        $deleted++
    }
}
if ($deleted -eq 0) { 'ok: no stale local branches' } else { "ok: cleaned $deleted branch(es)" }
