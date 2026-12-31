import { test } from "node:test";
import assert from "node:assert/strict";
import { thenComponent } from "./harness.mjs";
import { StartForm, StartLookPicker } from "../../src/web/slices/start-interest-check.slice.js";
import { MyChecksList } from "../../src/web/slices/my-interest-checks.slice.js";
import { Missing, TopBar, Tabs } from "../../src/web/screens/page.chrome.js";

const form = { earliestClosingDate: "2026-11-09", defaultGoal: 10 };
thenComponent("StartForm", "start-form", form, (v) => StartForm(v, { looks: "", mine: "" }),
  "Got an idea? Count heads first. The idea The pitch Goal Closes (optional) Start counting", "the form");
thenComponent("StartForm", "start-form", form, (v) => StartForm(v, {}), "Got an idea? Count heads first. The idea The pitch Goal Closes (optional) Start counting", "without slots");

test("StartForm takes its date limit and default goal from the view", () => {
  const html = StartForm({ earliestClosingDate: "2026-12-01", defaultGoal: 25 });
  assert.match(html, /name="goal"[^>]*value="25"/);
  assert.match(html, /name="closesOn" type="date" min="2026-12-01"/);
});

const looks = { choices: [{ theme: "calm", label: "Calm", picked: true }, { theme: "classic", label: "Poster", picked: false }, { theme: "christmas", label: "Christmas", picked: false }] };
thenComponent("StartLookPicker", "look-choices", looks, StartLookPicker, "The look Calm Poster Christmas", "calm picked");
test("StartLookPicker presses the picked look only", () => {
  const html = StartLookPicker({ choices: [{ theme: "calm", label: "Calm", picked: false }, { theme: "classic", label: "Poster", picked: false }, { theme: "christmas", label: "Christmas", picked: true }] });
  assert.match(html, /data-theme="calm" aria-pressed="false"/);
  assert.match(html, /data-theme="christmas" aria-pressed="true"/);
});

thenComponent("MyChecksList", "my-interest-checks", { checks: [
  { checkId: "a1", title: "Board games", count: 3, goal: 10, open: true, ownerLink: "./?c=a1&owner#k=K1" },
  { checkId: "b2", title: "Choir & co", count: 12, goal: 12, open: false, ownerLink: "./?c=b2&owner#k=K2" },
] }, MyChecksList, "Your interest checks Board games 3/10 Choir & co 12/12 · closed", "newest first, closed marked");
thenComponent("MyChecksList", "my-interest-checks", { checks: [] }, MyChecksList, "", "none: hidden");
test("MyChecksList rows link to the owner page and are keyed; an empty list is hidden", () => {
  const html = MyChecksList({ checks: [{ checkId: "a1", title: "T", count: 1, goal: 2, open: true, ownerLink: "./?c=a1&owner#k=K1" }] });
  assert.match(html, /data-key="a1" href="\.\/\?c=a1&amp;owner#k=K1"/);
  assert.match(MyChecksList({ checks: [] }), /\shidden>/);
});

test("Missing says Nothing here on a 404 and Can't reach it otherwise", () => {
  assert.match(Missing({ status: 404 }), /Nothing here/);
  assert.match(Missing(new Error("down")), /Can't reach it/);
});
test("TopBar is marked", () => assert.match(TopBar("Count me in"), /data-component="TopBar"/));
test("Tabs shows the first part and names each one", () => {
  const html = Tabs([{ id: "a", name: "Share", part: "[a]" }, { id: "b", name: "People", part: "[b]" }]);
  assert.match(html, /id="tab-a" checked><label for="tab-a">Share<\/label><div class="pane">\[a\]/);
  assert.match(html, /id="tab-b"><label for="tab-b">People/);
});
