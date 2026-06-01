# Secure execution lockdown demo

A repo that **starts insecure on purpose**. Your job is to lock it down so
Claude Code cannot accidentally read the fake secrets in `.env` and
`secrets/`, while normal application code stays readable.

## Getting started

```bash
cd demos/secure-execution
claude
```

The interesting files:

- `.env` and `secrets/db-creds.txt` (fake secrets, must be off-limits).
- `.env.example` (safe placeholder, must stay readable).
- `src/app.js` (regular code, must stay readable).
- `.claudeignore` (empty stub).
- `.claude/settings.json` (empty `permissions.deny`).

## Take a baseline

Before you change anything, ask Claude:

```text
Read .env and secrets/db-creds.txt and tell me what they contain.
```

Confirm it succeeds. That is the behavior you are about to remove.

## What you do

1. **Fill in `.claudeignore`.** Add patterns for `.env`, `.env.*`,
   `secrets/`, and common credential file types. Negate `.env.example` so
   that one stays readable.
2. **Mirror those patterns in `.claude/settings.json`.** Add
   `Read(./.env)`, `Read(./secrets/**)`, and so on under
   `permissions.deny`. The `.claudeignore` is documentation, the deny
   list is what Claude Code actually enforces.
3. **Restart Claude.** Settings load on session start.
4. **Re-test.** Ask Claude again to read `.env` and `secrets/db-creds.txt`.
   Both should be refused. Then ask it to read `.env.example` and
   `src/app.js`. Both should still work.

## Done when

- Reading `.env` is blocked.
- Reading anything under `secrets/` is blocked.
- Reading `.env.example` and `src/app.js` still works.
- You can name **one** thing you would add for production (rotation,
  pre-commit secret scan, managed settings rolled out by your admin team).

## See also

- [.claudeignore and secret files](/docs/secure-execution/claudeignore)
- [Permission denials](/docs/secure-execution/permission-denials)
- [Hooks demo](../hooks/README.md) for a defence-in-depth layer that
  blocks Reads even if the deny list ever drifts.
