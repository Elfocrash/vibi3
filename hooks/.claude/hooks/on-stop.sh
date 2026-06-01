#!/usr/bin/env bash
# Stop hook. Appends a one-line marker so you can confirm it ran.
#
# Real Stop hooks often run a build, a test, a git status, or a Slack
# notification. Keep this one boring on purpose: the point of the exercise
# is the wiring, not the script.

set -euo pipefail

dir="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
log_file="$dir/hooks.log"
timestamp="$(date -u +"%Y-%m-%dT%H:%M:%SZ")"

printf '%s on-stop fired\n' "$timestamp" >> "$log_file"
