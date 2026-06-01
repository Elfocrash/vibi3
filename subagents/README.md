# Subagents demo

A small Node.js library you use to practice **defining and delegating to
subagents** in Claude Code. The library has a few bugs and very few tests
on purpose, so the subagents have something real to chew on.

## Getting started

```bash
cd demos/subagents
npm install
npm test
```

You should see two passing tests. Source is in `src/`, tests in `tests/`.

## What you do

1. **Look at the stubs** in `.claude/agents/`. There are two of them:
   `code-reviewer.md` and `test-finder.md`. Each has frontmatter and a
   to-do list. Finish them so each subagent has a clear description, a
   focused prompt, and the right tool set.
2. **Try them one at a time.** Start Claude in this folder and ask
   *"use the code-reviewer subagent to review src/user-service.js"*. Watch
   it spawn. Read the output.
3. **Run them in parallel.** Ask *"use the code-reviewer and test-finder
   subagents in parallel: code-reviewer on src/, test-finder on the whole
   repo. Merge their findings."*
4. **Compare** the parallel run against doing both pieces of work in the
   main conversation by hand. Note the speed difference and whether the
   main thread context stays cleaner.

## Done when

- Both subagents have non-stub frontmatter and prompts.
- You can demo a single-shot delegation to one subagent and a parallel
  delegation to both.
- You can name **one** kind of work in your real job that is a good fit
  for a subagent and one that is not.

## Hint

Claude Code subagent docs:
[Custom subagents](https://code.claude.com/docs/en/sub-agents).
