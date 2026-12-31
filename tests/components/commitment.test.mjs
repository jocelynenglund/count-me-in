import { test } from "node:test";
import assert from "node:assert/strict";
import { thenComponent } from "./harness.mjs";
import { CommitmentMeter } from "../../src/web/slices/commitment-meter.slice.js";
import { MyCommitment } from "../../src/web/slices/my-commitment.slice.js";
import { MyProgress } from "../../src/web/slices/my-progress.slice.js";
import { MyReminders } from "../../src/web/slices/my-reminders.slice.js";
import { WhoHasCommitted } from "../../src/web/slices/who-has-committed.slice.js";
import { CommitButton } from "../../src/web/slices/commit.slice.js";
import { DropButton } from "../../src/web/slices/drop-my-commitment.slice.js";
import { OnTrackButton } from "../../src/web/slices/mark-on-track.slice.js";
import { CompletedButton } from "../../src/web/slices/mark-completed.slice.js";
import { RemindMeForm, chosenOnCard } from "../../src/web/slices/choose-reminders.slice.js";
import { StopRemindersButton } from "../../src/web/slices/stop-reminders.slice.js";
import { StartCommitmentButton } from "../../src/web/slices/start-a-commitment.slice.js";
import { TurnIntoCommitmentButton } from "../../src/web/slices/turn-into-a-commitment.slice.js";

const all = { goal: 27, committed: 15, onTrack: 8, completed: 3, interested: 0 };
thenComponent("CommitmentMeter", "commitment-meter", all, CommitmentMeter, "15 of 27 committed 3 completed 8 on track", "one of each: the quiet ones aren't counted out");
thenComponent("CommitmentMeter", "commitment-meter", { goal: 27, committed: 1, onTrack: 0, completed: 0, interested: 2 }, CommitmentMeter, "1 of 27 committed 2 more interested", "just started");
thenComponent("CommitmentMeter", "commitment-meter", { goal: 27, committed: 0, onTrack: 0, completed: 0, interested: 0 }, CommitmentMeter, "0 of 27 committed", "nobody yet");
const count = (v, kind) => CommitmentMeter(v).match(new RegExp(`<b class="${kind}" title`, "g"))?.length ?? 0;
test("CommitmentMeter draws each person once, in one colour, and the goal's empty places", () => {
  assert.deepEqual(["done", "track", "said", ""].map((k) => count(all, k)), [3, 8, 4, 12]);
  assert.deepEqual(["said", ""].map((k) => count({ goal: 2, committed: 3, onTrack: 0, completed: 0, interested: 0 }, k)), [3, 0], "more people than the goal");
});
test("pointing at blue says how many committed in all, and nothing says how many are quiet", () => {
  assert.match(CommitmentMeter(all), /<b class="said" title="15 committed">/);
  assert.doesNotMatch(CommitmentMeter(all), /\b4 /);
});
test("a big goal is one bar, not hundreds of squares", () => {
  const html = CommitmentMeter({ goal: 1000, committed: 500, onTrack: 100, completed: 50, interested: 0 });
  assert.match(html, /class="bar"/); assert.match(html, /<b class="track" style="flex:100"/);
});

const parts = { commit: "[commit]", addName: "[addName]", progress: "[progress]", reminders: "[reminders]", leave: "[leave]", drop: "[drop]" };
const mine = (v) => MyCommitment(v, parts);
thenComponent("MyCommitment", "my-commitment", { status: "open" }, mine, "[commit]", "new here");
thenComponent("MyCommitment", "my-commitment", { status: "interested" }, mine, "You were interested, and now it's a commitment. Do you commit? [commit] [leave]", "counted in before");
thenComponent("MyCommitment", "my-commitment", { status: "committed" }, mine, "You've committed [addName] [progress] [reminders] [drop]", "committed, no name yet");
thenComponent("MyCommitment", "my-commitment", { status: "committed", name: "Ann" }, mine, "You've committed, Ann [progress] [reminders] [drop]", "committed, with a name");
thenComponent("MyCommitment", "my-commitment", { status: "closed" }, mine, "", "closed: nothing");

const progress = (v) => MyProgress(v, { onTrack: "[onTrack]", completed: "[completed]" });
thenComponent("MyProgress", "my-progress", { progress: "quiet" }, progress, "Have you completed it, or are you on track? [completed] [onTrack]", "quiet: the question");
thenComponent("MyProgress", "my-progress", { progress: "on track" }, progress, "You're on track. Completed it? [completed] [onTrack]", "on track: both answers stay");
thenComponent("MyProgress", "my-progress", { progress: "completed" }, progress, "You completed it. Well done!", "completed: no buttons");
thenComponent("MyProgress", "my-progress", { progress: "none" }, progress, "", "not committed: nothing");

const reminders = (v) => MyReminders(v, { form: "[form]", stop: "[stop]" });
thenComponent("MyReminders", "my-reminders", { status: "off" }, reminders, "Remind me [form]", "none chosen");
thenComponent("MyReminders", "my-reminders", { status: "on", howOften: "every week", day: "Sunday", time: "19:00" }, reminders, "We remind you every Sunday at 19:00 Change it [form] [stop]", "every week");
thenComponent("MyReminders", "my-reminders", { status: "on", howOften: "every day", time: "08:00" }, reminders, "We remind you every day at 08:00 Change it [form] [stop]", "every day");
thenComponent("MyReminders", "my-reminders", { status: "none" }, reminders, "", "not committed, or completed: nothing");

const who = (v) => WhoHasCommitted(v, { turn: "[turn]" });
thenComponent("WhoHasCommitted", "who-has-committed", { commitment: true, people: [{ name: "Ann", progress: "on track" }, { name: "Someone", progress: "quiet" }] }, who, "Committed Ann on track Someone", "quiet is not mentioned");
thenComponent("WhoHasCommitted", "who-has-committed", { commitment: true, people: [] }, who, "Nobody has committed yet. Share the link.", "nobody yet");
thenComponent("WhoHasCommitted", "who-has-committed", { commitment: false, people: [] }, who, "[turn]", "an interest check: the way to turn it");
test("WhoHasCommitted escapes names", () => assert.match(who({ commitment: true, people: [{ name: "<b>x", progress: "quiet" }] }), /&lt;b&gt;x/));

thenComponent("CommitButton", "(none)", undefined, CommitButton, "I commit", "the button");
thenComponent("DropButton", "(none)", undefined, DropButton, "Changed your mind? Not any more", "the button");
thenComponent("OnTrackButton", "(none)", undefined, OnTrackButton, "On track", "the button");
thenComponent("CompletedButton", "(none)", undefined, CompletedButton, "Completed", "the button");
thenComponent("StopRemindersButton", "(none)", undefined, StopRemindersButton, "Stop reminding me", "the button");
thenComponent("RemindMeForm", "(none)", undefined, RemindMeForm,
  "When Mondays Tuesdays Wednesdays Thursdays Fridays Saturdays Sundays Every day Time A notification from this browser, no email. It asks if you've completed it or are on track. Remind me", "the form");
thenComponent("StartCommitmentButton", "(none)", undefined, StartCommitmentButton,
  "Start a commitment instead For something you'll do together: people say \"I commit\", and can mark themselves on track or completed.", "the button");
thenComponent("TurnIntoCommitmentButton", "(none)", undefined, TurnIntoCommitmentButton,
  "Turn it into a commitment People go from \"I'd be in\" to \"I will\". Everyone who's in is asked to commit the next time they open the page.", "the button");

const card = (open) => (v) => MyCommitment(v, { ...parts, count: "[count]", open });
thenComponent("MyCommitment", "my-commitment", { status: "open" }, card(), "[count][commit]", "card: one tap to commit");
thenComponent("MyCommitment", "my-commitment", { status: "interested" }, card(), "[count] Commit? You were interested, and now it's a commitment. Do you commit? [commit] [leave]", "card: counted in before");
thenComponent("MyCommitment", "my-commitment", { status: "committed" }, card(), "[count] Committed Progress [progress] Remind me [reminders] You You've committed [addName][drop]", "card: committed");
thenComponent("MyCommitment", "my-commitment", { status: "closed" }, card(), "[count]", "card: closed");
test("the card is folded until you press it, and unfolded after a tap", () => {
  assert.doesNotMatch(card(false)({ status: "committed" }), /<details[^>]* open/);
  assert.match(card(true)({ status: "committed" }), /<details[^>]* open/);
});
test("the choice made on the card is ready on the full page; anything else is ignored", () => {
  assert.deepEqual(chosenOnCard("#remind=Friday%2C08%3A30&p=abc"), { when: "Friday", time: "08:30" });
  for (const bad of ["", "#remind", "#remind=Someday,08:30", '#remind=Friday,"><b>', "#remind=Friday,25:00"]) assert.equal(chosenOnCard(bad), undefined);
  assert.match(RemindMeForm({ when: "every day", time: "08:30" }), /<option value="every day" selected>[^]*value="08:30"/);
});
const inTab = (v) => MyReminders(v, { form: "[form]", stop: "[stop]", bare: true });
thenComponent("MyReminders", "my-reminders", { status: "off" }, inTab, "[form]", "in its tab: the form at once");
thenComponent("MyReminders", "my-reminders", { status: "none" }, inTab, "Nothing left to remind you of.", "in its tab, completed");
