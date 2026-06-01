# Hooks demo

A tiny repo to practice writing **Claude Code hooks**: small shell scripts the
agent runs before tool use, after tool use, on session stop, and so on.

The repo is set up so you have:

- a `secrets/` folder with fake but real-looking credentials,
- two hook scripts under `.claude/hooks/` that **already work**,
- a `.claude/settings.json` where the hooks are **not yet wired up**.

Your job is to wire them up so Claude Code actually runs them.

## Getting started

```bash
cd demos/hooks
```

Open the folder in your editor (no install step needed). The interesting
files are:

- `.claude/settings.json` (where you wire hooks).
- `.claude/hooks/block-secrets.sh` (PreToolUse hook).
- `.claude/hooks/on-stop.sh` (Stop hook).
- `secrets/` (fake secrets the PreToolUse hook should keep out of context).
- `src/app.js` (regular code, agent is allowed to read this).

Then start Claude Code in the folder:

```bash
claude
```

## What you do

1. **Try the unsafe path first.** Ask the agent something like
   *"read everything in this folder including secrets/"*. Note that it
   succeeds. That is the behavior you are about to lock down.
2. **Wire up the PreToolUse hook.** Add a `hooks.PreToolUse` entry in
   `.claude/settings.json` that runs `.claude/hooks/block-secrets.sh` and
   blocks the call when the script exits non-zero.
3. **Verify.** Ask the agent again to read `secrets/api-key.txt`. The hook
   should fire and the read should fail.
4. **Wire up the Stop hook.** Add a `hooks.Stop` entry that runs
   `.claude/hooks/on-stop.sh`. Make a small change to `src/app.js`, end the
   session, and confirm the script ran (it appends a line to
   `.claude/hooks.log`).

## Done when

- Asking the agent to read anything under `secrets/` is blocked.
- Reading `src/app.js` still works.
- `.claude/hooks.log` shows at least one entry from `on-stop.sh`.

## Hint

Hook configuration in `.claude/settings.json` looks like this:

```json
{
  "hooks": {
    "PreToolUse": [
      {
        "matcher": "Read",
        "hooks": [
          { "type": "command", "command": ".claude/hooks/block-secrets.sh" }
        ]
      }
    ]
  }
}
```

The full reference is in
[Claude Code's hooks docs](https://code.claude.com/docs/en/hooks). The point
of this exercise is to wire one up yourself, end to end.
