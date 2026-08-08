#!/bin/zsh

# Commits and pushes non-ignored Unity project changes to the configured origin.
# This is intentionally one-way: remote changes must be pulled and reviewed manually.
set -euo pipefail

project_dir="${0:A:h:h}"
lock_dir="$project_dir/.git/auto-sync.lock"

if ! mkdir "$lock_dir" 2>/dev/null; then
  exit 0
fi

cleanup() {
  rmdir "$lock_dir" 2>/dev/null || true
}
trap cleanup EXIT

cd "$project_dir"
git add -A

if ! git diff --cached --quiet; then
  git commit -m "Auto-sync $(date '+%Y-%m-%d %H:%M:%S')"
fi

git push origin main
