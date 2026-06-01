---
name: code-reviewer
description: Stub. Fill this out so Claude knows when to delegate code review work to this subagent.
tools: Read, Grep, Glob, Bash
---

# code-reviewer (stub)

This file is on purpose only half-written. Your job in the exercise is to
finish it so Claude has a reusable subagent for code reviews.

Things to add:

- A clear, opinionated description (frontmatter `description`) so Claude
  picks this subagent automatically when the user asks for a review.
- A short prompt that tells the subagent what to focus on (correctness,
  readability, security, missing tests). Keep it focused.
- A reminder to only read code, not edit it. Reviewers should not write
  changes during their own pass.
