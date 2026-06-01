// A tiny user service. Plenty of branches. A few small bugs. Some are
// covered by tests, most are not. Subagents are great at fanning out to
// audit code like this in parallel.

const users = new Map();

export function createUser(id, name, role = "member") {
  if (!id) throw new Error("id required");
  if (typeof name !== "string" || name.length === 0) {
    throw new Error("name required");
  }
  if (!["member", "admin", "guest"].includes(role)) {
    throw new Error(`unknown role ${role}`);
  }
  if (users.has(id)) throw new Error(`user ${id} already exists`);
  users.set(id, { id, name, role, createdAt: Date.now() });
  return users.get(id);
}

export function getUser(id) {
  return users.get(id);
}

export function deleteUser(id) {
  // Bug: returns true even if the user did not exist.
  users.delete(id);
  return true;
}

export function promote(id) {
  const user = users.get(id);
  if (!user) return null;
  if (user.role === "guest") {
    // Bug: should require an explicit step from guest to member.
    user.role = "admin";
  } else if (user.role === "member") {
    user.role = "admin";
  }
  return user;
}

export function listAdmins() {
  const out = [];
  for (const u of users.values()) {
    if (u.role == "admin") out.push(u); // Loose equality on a string compare.
  }
  return out;
}

export function reset() {
  users.clear();
}
