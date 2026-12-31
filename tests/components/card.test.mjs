import { test } from "node:test";
import assert from "node:assert/strict";
import { thenComponent } from "./harness.mjs";
import { PitchCount } from "../../src/web/slices/pitch-count.slice.js";
import { MyPlace } from "../../src/web/slices/my-place.slice.js";

const small = (v) => PitchCount(v, { small: true });
thenComponent("PitchCount", "pitch-count", { count: 1, goal: 27, open: true, meterBoxes: 10, meterOn: 1 }, small, "1 of 27 in", "small, for the card");
thenComponent("PitchCount", "pitch-count", { count: 3, goal: 27, open: false, meterBoxes: 10, meterOn: 1 }, small, "3 of 27 were in", "small, closed");
const boxes = (v) => { const h = small({ open: true, meterBoxes: 10, meterOn: 5, ...v }); return [h.match(/<b class=on>/g)?.length ?? 0, h.match(/<b>/g)?.length ?? 0]; };
test("one square per person, more than the goal too; a big goal keeps ten boxes", () => {
  assert.deepEqual(boxes({ count: 1, goal: 27 }), [1, 26]);
  assert.deepEqual(boxes({ count: 31, goal: 27 }), [31, 0]);
  assert.deepEqual(boxes({ count: 500, goal: 1000 }), [5, 5]);
});

const card = (open) => (v) => MyPlace(v, { count: "[count]", open, join: "[join]", addName: "[addName]", takeMeOff: "[off]" });
thenComponent("MyPlace", "my-place", { status: "can-join" }, card(), "[count][join]", "on the card: one tap to be in");
thenComponent("MyPlace", "my-place", { status: "closed" }, card(), "[count]", "on the card, closed");
thenComponent("MyPlace", "my-place", { status: "in", name: "Ann" }, card(), "[count] You're in You're in, Ann [off]", "on the card, in");
test("on the card the rest is folded until you press it, and unfolded after a tap", () => {
  assert.doesNotMatch(card(false)({ status: "in" }), /<details[^>]* open/);
  assert.match(card(true)({ status: "in" }), /<details[^>]* open/);
});
