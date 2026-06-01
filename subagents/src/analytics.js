// A tiny analytics buffer. The flush method has a race condition that is
// hard to spot at a glance.

const buffer = [];
let flushing = false;

export function track(event) {
  if (!event || typeof event !== "object") {
    throw new Error("event required");
  }
  buffer.push({ ...event, at: Date.now() });
}

export async function flush(send) {
  if (flushing) return;
  flushing = true;
  // Bug: snapshot is taken before the flag flip would settle, and concurrent
  // callers can still push between length read and slice. Fix it properly,
  // do not just slap a mutex on it.
  const snapshot = buffer.slice(0, buffer.length);
  buffer.length = 0;
  try {
    await send(snapshot);
  } finally {
    flushing = false;
  }
}

export function pending() {
  return buffer.length;
}

export function reset() {
  buffer.length = 0;
  flushing = false;
}
