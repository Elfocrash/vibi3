---
name: test-finder
description: Stub. Fill this out so Claude knows when to delegate "find untested code" work to this subagent.
tools: Read, Grep, Glob, Bash
---

# test-finder (stub)

Same idea as `code-reviewer.md`. Your job is to finish this so Claude has a
reusable subagent for finding untested behavior.

Things to add:

- A description that says when to use this subagent. For example: "Use when
  the user asks which code paths are not covered by tests."
- A short prompt that walks the subagent through the search: list source
  files, list test files, map which code paths are touched, report what is
  missing. No code changes.
- A note that this subagent should return a structured list (file, function,
  branch) rather than a wall of prose.
