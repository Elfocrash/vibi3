# Performance improvements demo

A small .NET minimal API with EF Core and SQLite. The endpoints work, but
each one has a deliberate performance issue. The goal of the exercise is to
**measure first**, then ask your agent to find and fix the issues with
evidence.

## Getting started

```bash
cd demos/performance-improvements
dotnet run
```

The API starts on `http://localhost:5090`. The first run creates and seeds a
local SQLite database (`demo.db`) with 200 customers, a few thousand orders,
and tens of thousands of order items.

Try the endpoints:

```bash
curl http://localhost:5090/api/orders
curl "http://localhost:5090/api/customers/by-country?country=GB"
curl http://localhost:5090/api/orders/1/total
curl http://localhost:5090/api/skus/csv
```

## Take a baseline

Before you change anything, capture how slow each endpoint is. Pick whichever
tool you have handy:

```bash
# Wall-clock timing with curl
curl -w "\n%{time_total}s\n" -o /dev/null -s http://localhost:5090/api/orders

# Or a small load test with hey (https://github.com/rakyll/hey)
hey -n 200 -c 10 http://localhost:5090/api/orders
```

Write the numbers down. You will compare against them after each fix.

## What's wrong with it (for instructors)

Every endpoint has at least one issue worth catching:

- `GET /api/orders`: classic **N+1** query, plus no paging.
- `GET /api/customers/by-country`: filters in memory after pulling the whole
  table.
- `GET /api/orders/{id}/total`: **sync over async** with `.Result`.
- `GET /api/skus/csv`: string concatenation in a hot loop.

The exercise asks the learner to ground each hypothesis in a file and symbol,
fix one at a time, and **re-measure** after each change. "We made it faster"
without a number does not count.

## Next

Open the
[Performance improvements exercise](../../workshop-docs/content/docs/exercises/performance-improvements.mdx)
in the docs and follow the steps.
