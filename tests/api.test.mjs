// What the page does when the host is busy or away.
import { test } from "node:test";
import assert from "node:assert/strict";
globalThis.location ??= { hostname: "test.invalid" };
const { req, BUSY_WAITS } = await import("../src/web/lib/api.js");

const answers = (...list) => { const sent = []; globalThis.fetch = async (url, o) => { sent.push(o.method); const a = list[Math.min(sent.length, list.length) - 1]; if (a instanceof Error) throw a; return { ok: a[0] < 400, status: a[0], text: async () => a[1] }; }; return sent; };
const waits = (t) => { const seen = []; t.mock.method(globalThis, "setTimeout", (fn, ms) => { seen.push(ms); queueMicrotask(fn); }); return seen; };

test("the host is busy for a moment: it waits, sends it again, and nobody sees a 429", async (t) => {
  const seen = waits(t); const sent = answers([429, ""], [200, '{"ok":true}']);
  assert.deepEqual(await req("POST", "/checks/a/interest", { body: {} }), { ok: true });
  assert.equal(sent.length, 2); assert.deepEqual(seen, [BUSY_WAITS[0]]);
});

test("still busy: it gives up with a sentence, after more than the host's 10 seconds", async (t) => {
  waits(t); const sent = answers([429, ""]);
  await assert.rejects(req("POST", "/x"), { message: "It's busy just now. Wait a few seconds and try again.", status: 429 });
  assert.equal(sent.length, 3); assert.ok(BUSY_WAITS.reduce((a, b) => a + b) > 10000);
});

test("the app's own limit says why, and is not tried again", async () => {
  const sent = answers([429, '{"error":"Too many tries. Wait a little and try again."}']);
  await assert.rejects(req("POST", "/x"), { message: "Too many tries. Wait a little and try again." });
  assert.equal(sent.length, 1);
});

test("a refusal is shown as the API gave it, once", async () => {
  const sent = answers([409, '{"error":"You\'re already counted in"}']);
  await assert.rejects(req("POST", "/x"), { message: "You're already counted in", status: 409 }); assert.equal(sent.length, 1);
});

test("the host is away or answers with a page: a sentence, and a write is not sent twice", async () => {
  let sent = answers(new TypeError("Failed to fetch"));
  await assert.rejects(req("POST", "/x"), { message: "Can't reach it just now. Try again in a moment." }); assert.equal(sent.length, 1);
  sent = answers([503, "<html>"]);
  await assert.rejects(req("POST", "/x"), { message: "That didn't work. Try again in a moment.", status: 503 }); assert.equal(sent.length, 1);
});
