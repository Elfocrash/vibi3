import { describe, it, expect, beforeEach } from "vitest";
import { createUser, getUser, reset } from "../src/user-service.js";

describe("user-service", () => {
  beforeEach(() => reset());

  it("creates a user", () => {
    const u = createUser("u1", "Alice");
    expect(u.role).toBe("member");
  });

  it("rejects missing name", () => {
    expect(() => createUser("u2", "")).toThrow();
  });
});
