# MCP demo: Context7

Practice installing an MCP server and feeling the difference it makes. The
target server is **Context7**, which lets Claude pull current library docs
on demand instead of relying on what is already in its training data.

This demo deliberately ships with **almost no starter code**. The point is
the wiring, not the code base.

## Getting started

```bash
cd demos/mcp-context7
claude
```

You only need an editor and Claude Code. No install step.

## What you do

### 1. Take a baseline (without Context7)

Without installing anything, ask Claude:

```text
Write a 15-line C# example that uses the latest OpenTelemetry .NET API to
trace an HTTP request and a custom span. Cite the package versions you
expect to use.
```

Save what it gives you in `baseline.cs` (a stub file is in the folder for
you to overwrite). Note any version numbers it picked out of memory.

### 2. Install the Context7 MCP

Follow the official install steps in the docs. The minimum is registering
the server in your Claude Code MCP config so `/mcp` lists `context7`.

Useful link:
[Context7](https://github.com/upstash/context7).

### 3. Ask the same question, with Context7 available

Reset or `/clear` your conversation, then ask:

```text
Use the context7 MCP to look up the latest OpenTelemetry .NET API. Then
write the same 15-line example, citing the doc references context7
returned.
```

Save that output as `with-context7.cs` (also a stub).

### 4. Compare

Open both files side by side. Look for:

- **Package versions.** Did Context7 change which packages or versions
  Claude picked?
- **API surface.** Did Claude reach for newer APIs (for example
  `ActivitySource` over older static helpers)?
- **Tool transcript.** When Context7 was active, did Claude actually call
  it? Look for tool calls in the transcript.

## Done when

- The Context7 server shows up under `/mcp` and Claude lists it among its
  tools.
- You can describe **one** real task at your job where Context7 (or another
  MCP) would have changed Claude's answer.
- You can describe **one** task where MCP would not help, so you do not
  reach for it on every prompt.

## Why this is the exercise

MCP servers are most useful when they give Claude access to information it
does not have, or to systems it cannot reach by default (your design tool,
your docs, your browser, a private API). Context7 is the easiest one to
install and the fastest one to feel the difference.

If you want more MCP exercises after this, the docs section
[Try an MCP](/docs/model-context-protocol/try-an-mcp) lists Playwright,
Pencil, and Dometrain too.
