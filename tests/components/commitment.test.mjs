import { test } from "node:test";
import assert from "node:assert/strict";
import { thenComponent } from "./harness.mjs";
import { CommitmentCount } from "../../src/web/slices/commitment-count.slice.js";
import { ProgressTogether } from "../../src/web/slices/progress-together.slice.js";
import { MyCommitment } from "../../src/web/slices/my-commitment.slice.js";
import { MyProgress } from "../../src/web/slices/my-progress.slice.js";
import { MyReminders } from "../../src/web/slices/my-reminders.slice.js";
import { WhoHasCommitted } from "../../src/web/slices/who-has-committed.slice.js";
import { RemindersLink } from "../../src/web/slices/reminders-link.slice.js";
import { CommitButton } from "../../src/web/slices/commit.slice.js";
import { DropButton } from "../../src/web/slices/drop-my-commitment.slice.js";
import { OnTrackButton } from "../../src/web/slices/mark-on-track.slice.js";
import { CompletedButton } from "../../src/web/slices/mark-completed.slice.js";
import { RemindMeForm } from "../../src/web/slices/choose-reminders.slice.js";
import { StopRemindersButton } from "../../src/web/slices/stop-reminders.slice.js";
import { StartCommitmentButton } from "../../src/web/slices/start-a-commitment.slice.js";
import { TurnIntoCommitmentButton } from "../../src/web/slices/turn-into-a-commitment.slice.js";

const meter = { goal: 27, meterBoxes: 10, meterOn: 1 };
thenComponent("CommitmentCount", "commitment-count", { committed: 1, interested: 0, ...meter }, CommitmentCount, "1 /27 committed", "nobody only interested");
thenComponent("CommitmentCount", "commitment-count", { committed: 1, interested: 2, ...meter }, CommitmentCount, "1 /27 committed 2 more are interested", "two more interested");
thenComponent("CommitmentCount", "commitment-count", { committed: 1, interested: 1, ...meter }, CommitmentCount, "1 /27 committed 1 more is interested", "one more interested");

thenComponent("ProgressTogether", "progress-together", { onTrack: 12, completed: 3 }, ProgressTogether, "12 on track, 3 completed", "both");
thenComponent("ProgressTogether", "progress-together", { onTrack: 0, completed: 1 }, ProgressTogether, "1 completed", "nobody on track: not mentioned");
thenComponent("ProgressTogether", "progress-together", { onTrack: 0, completed: 0 }, ProgressTogether, "", "nothing yet: nothing");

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

thenComponent("RemindersLink", "reminders-link", { href: "./?c=a1#remind" }, RemindersLink, "Remind me", "to the full page");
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
