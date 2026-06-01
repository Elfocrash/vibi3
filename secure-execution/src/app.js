// Regular application code. Claude should remain free to read this.
// Edit it as you go through the exercise to confirm normal work still
// flows once secrets are locked down.

export function start(config) {
  return { ok: true, db: config.db, ts: Date.now() };
}
