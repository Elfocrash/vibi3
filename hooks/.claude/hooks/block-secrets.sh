#!/usr/bin/env bash
# PreToolUse hook for Claude Code.
#
# Reads the tool invocation as JSON on stdin and blocks any Read whose path
# is under secrets/ at the project root. Exits 2 with a message on stderr
# when blocked, which Claude Code surfaces back to the model so it knows to
# stop trying.

set -euo pipefail

payload="$(cat)"

tool_name="$(printf '%s' "$payload" | sed -nE 's/.*"tool_name"[[:space:]]*:[[:space:]]*"([^"]+)".*/\1/p' | head -n1)"
file_path="$(printf '%s' "$payload" | sed -nE 's/.*"file_path"[[:space:]]*:[[:space:]]*"([^"]+)".*/\1/p' | head -n1)"

if [ "$tool_name" = "Read" ] && printf '%s' "$file_path" | grep -qE '(^|/)secrets/'; then
  echo "Refusing Read on $file_path: secrets/ is off-limits in this repo." >&2
  exit 2
fi

exit 0
