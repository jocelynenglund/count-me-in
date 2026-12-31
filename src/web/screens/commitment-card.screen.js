// embed.html?c=<id> when it is a commitment: committing and how it goes, inside another page.
export const screen = "Embedded commitment";
import { read as readCommitmentMeter, CommitmentMeter } from "../slices/commitment-meter.slice.js";
import { read as readMyCommitment, MyCommitment } from "../slices/my-commitment.slice.js";
import { read as readMyProgress, MyProgress } from "../slices/my-progress.slice.js";
import { read as readMyReminders, MyReminders } from "../slices/my-reminders.slice.js";
import { RemindMeForm, wire as wireRemindMe } from "../slices/choose-reminders.slice.js";
import { StopRemindersButton, wire as wireStopReminders } from "../slices/stop-reminders.slice.js";
import { CommitButton, wire as wireCommit } from "../slices/commit.slice.js";
import { AddMyNameForm, wire as wireAddMyName } from "../slices/add-my-name.slice.js";
import { OnTrackButton, wire as wireOnTrack } from "../slices/mark-on-track.slice.js";
import { CompletedButton, wire as wireCompleted } from "../slices/mark-completed.slice.js";
import { TakeMeOffButton, wire as wireTakeMeOff } from "../slices/change-my-mind.slice.js";
import { DropButton, wire as wireDrop } from "../slices/drop-my-commitment.slice.js";
import { Missing } from "./page.chrome.js";
import { show, showError, root } from "./page.screen.js";

/** Resolves to whether there was a commitment to show. `open`: with the rest unfolded, as after pressing a button in it. */
export async function showCommitmentCard(checkId, open = false) {
  let count, mine, progress, reminders;
  try { [count, mine, progress, reminders] = await Promise.all([readCommitmentMeter(checkId), readMyCommitment(checkId), readMyProgress(checkId), readMyReminders(checkId)]); }
  catch (err) { show("embed", Missing(err), "calm"); return false; }

  const place = MyCommitment(mine, {
    count: CommitmentMeter(count), open,
    commit: CommitButton(), leave: TakeMeOffButton(), addName: AddMyNameForm({ name: mine.suggestedName }), drop: DropButton(),
    progress: MyProgress(progress, { onTrack: OnTrackButton(), completed: CompletedButton() }),
    reminders: MyReminders(reminders, { form: RemindMeForm(undefined, { away: true }), stop: StopRemindersButton(), open: reminders.status === "off" }),
  });
  show("embed", place, "calm");

  const again = { checkId, onDone: () => showCommitmentCard(checkId, true), onError: showError };
  wireCommit(root(), again);
  wireAddMyName(root(), again);
  wireOnTrack(root(), again);
  wireCompleted(root(), again);
  wireTakeMeOff(root(), again);
  wireDrop(root(), again);
  wireRemindMe(root(), { ...again, away: true });
  wireStopReminders(root(), again);
  return true;
}
