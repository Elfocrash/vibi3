# Skills demo

A tiny repo to practice **writing a Claude Code skill**. You finish a
half-built `bug-reporter` skill, then trigger it on the bug planted in
`src/product-service.js`.

## Getting started

```bash
cd demos/skills
```

No install step. Open the folder in your editor and start Claude Code:

```bash
claude
```

The interesting files:

- `.claude/skills/bug-reporter/SKILL.md` (the stub you finish).
- `src/product-service.js` (a known bug for you to report).

## What you do

1. **Open the SKILL.md** and read the to-do list inside it.
2. **Finish the frontmatter description** so Claude picks the skill up
   automatically when someone describes a bug.
3. **Write the body** so Claude produces a structured report (title,
   steps, expected/actual, severity, suggested fix location).
4. **Trigger it.** Ask Claude in this repo: *"report a bug: priceFor in
   product-service.js gives wrong totals when discountPercent is non-zero."*
   Confirm Claude picks the skill and produces the structured report.

## Done when

- The skill triggers without you naming it explicitly.
- The output follows your template every time, on three different bug
  descriptions.
- You can name **one** other workplace skill you would author with the
  same shape (release notes, change-log entries, on-call summaries).

## Hint

Claude Code skills docs:
[Skills](https://code.claude.com/docs/en/skills).
