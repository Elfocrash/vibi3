import { describe, it, expect } from "vitest";
import { PriceCalculator } from "../src/pricing";

describe("PriceCalculator", () => {
  // The test suite is intentionally empty. Add tests as part of the exercise.
  // One starter test is included so the runner is wired up.
  it("returns 0 when quantity is 0", () => {
    const sut = new PriceCalculator();
    expect(sut.total(1000, 0)).toBe(0);
  });
});
