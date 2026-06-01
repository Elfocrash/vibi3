# Project notes for agents

A tiny Node.js library used in the **subagents** workshop exercise.

## Stack

- Plain JavaScript modules under `src/`.
- Vitest tests under `tests/`.
- No bundler, no framework, no TypeScript. Keep it that way.

## Commands

```bash
npm install
npm test
```

## What to know

- The code in `src/` contains a few small bugs and one race condition on
  purpose. Do not "fix everything you see" without being asked. The point
  of the exercise is to practice scoped subagent work.
- Tests are intentionally sparse. Most code paths are not covered.
