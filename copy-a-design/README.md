# Copy a design demo

A blank Next.js + Tailwind canvas. Recreate a design you like on top of it.

## Getting started

```bash
cd demos/copy-a-design
npm install
npm run dev
```

Then open the URL the terminal prints (usually `http://localhost:3000`). You
will see a placeholder homepage in `app/page.tsx`.

## How to use it

1. Drop a screenshot of a page or component you want to recreate into
   `references/`.
2. In your agent, attach the screenshot and ask it to rebuild the layout on
   `app/page.tsx` using **Tailwind classes only**. State the framework
   explicitly so the agent does not switch styling systems on you.
3. Refresh the dev tab and review. Send small follow-ups in plain language:
   "increase vertical rhythm", "left-align this column", "make the CTA
   full-width on mobile". Avoid vague asks like "make it look better".

## Stack notes for your agent

- Next.js 15 App Router (TypeScript).
- Tailwind v4 via `@tailwindcss/postcss` (already wired up).
- No component library. Roll your own elements with Tailwind classes.

## Next

Open the
[Copy a design exercise](../../workshop-docs/content/docs/exercises/copy-a-design.mdx)
and follow the steps.
