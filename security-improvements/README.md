# Security improvements demo

A deliberately vulnerable .NET 10 minimal API. Use it to practice asking your
agent to find and fix security issues.

> **Do not deploy this app.** It contains SQL injection, broken access
> control, and other holes on purpose. Run it locally only.

## Getting started

```bash
cd demos/security-improvements
dotnet run
```

The app starts on `http://localhost:5137` with the default launch profile.
Open `SecurityDemo.App.http` in your editor to try the endpoints, or use
`curl`.

## Where to start your agent

Open this folder (`demos/security-improvements`) in your editor and point
your agent at it. The two interesting files are:

- `Program.cs`: routes that mix safe and unsafe patterns.
- `DemoDatabase.cs`: in-memory SQLite seeded with sample users and products.

Then jump to the [Security improvements exercise](../../workshop-docs/content/docs/exercises/security-improvements.mdx)
in the docs and follow the steps there.

## What's wrong with it (for instructors)

The app is a foil for the exercise, so the issues are intentional:

- SQL injection in `/api/users/search` and `/api/users/filter`.
- SQL injection on insert in `/api/users/register`.
- IDOR / over-exposure of `SecretNote` in `/api/users/{id}`.
- Trust of a client-supplied identity header in `/api/me`.
- Open redirect in `/api/login/continue`.
- Verbose error responses leaking internals.

The goal is for learners to spot these, prioritise them, and fix a few with
your agent's help. Verification matters more than coverage.
