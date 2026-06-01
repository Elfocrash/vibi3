# Writing tests demo

A small `PriceCalculator` with plenty of branches and almost no tests. The
goal of the exercise is to grow coverage with a TDD-style loop.

Pick the language you prefer and follow that path. Both versions implement
the same logic so the list of cases worth testing is the same.

## Getting started: .NET path

```bash
cd demos/writing-tests/dotnet
dotnet test
```

You should see one passing test (the wired-up sanity check) and no failures.

The class lives in
[`Pricing/PriceCalculator.cs`](./dotnet/Pricing/PriceCalculator.cs). Tests
go in
[`Pricing.Tests/PriceCalculatorTests.cs`](./dotnet/Pricing.Tests/PriceCalculatorTests.cs).

## Getting started: TypeScript path

```bash
cd demos/writing-tests/typescript
npm install
npm test
```

Same shape: source in [`src/pricing.ts`](./typescript/src/pricing.ts), tests
in [`tests/pricing.test.ts`](./typescript/tests/pricing.test.ts).

## What to test

The calculator combines:

- bracket-tier discounts (5% from 10, 10% from 50, 15% from 100),
- a few promo codes including one that is expired,
- country-based VAT (GB 20%, DE 19%, US 0%, anything else 0%),
- input validation (negative price throws, zero quantity returns 0).

That is plenty of branches. Ask your agent to list the untested ones, then
add tests one at a time. After every edit, run the suite and require a green
exit code before you move on.

## Next

Open the
[Writing tests exercise](../../workshop-docs/content/docs/exercises/writing-tests.mdx)
in the docs and follow the loop.
