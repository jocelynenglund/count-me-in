// /?c=<id> when it is a commitment: committing, how it goes, and the reminders (public).
export const screen = "Commitment page";
import { read as readPitchCard, PitchCard } from "../slices/pitch-card.slice.js";
import { read as readPitchLook, PageTheme } from "../slices/pitch-look.slice.js";
import { read as readCommitmentCount, CommitmentCount } from "../slices/commitment-count.slice.js";
import { read as readProgressTogether, ProgressTogether } from "../slices/progress-together.slice.js";
import { read as readMyCommitment, MyCommitment } from "../slices/my-commitment.slice.js";
import { read as readMyProgress, MyProgress } from "../slices/my-progress.slice.js";
import { read as readMyReminders, MyReminders } from "../slices/my-reminders.slice.js";
import { CommitButton, wire as wireCommit } from "../slices/commit.slice.js";
import { AddMyNameForm, wire as wireAddMyName } from "../slices/add-my-name.slice.js";
import { OnTrackButton, wire as wireOnTrack } from "../slices/mark-on-track.slice.js";
import { CompletedButton, wire as wireCompleted } from "../slices/mark-completed.slice.js";
import { TakeMeOffButton, wire as wireTakeMeOff } from "../slices/change-my-mind.slice.js";
import { DropButton, wire as wireDrop } from "../slices/drop-my-commitment.slice.js";
import { RemindMeForm, wire as wireRemindMe } from "../slices/choose-reminders.slice.js";
import { StopRemindersButton, wire as wireStopReminders } from "../slices/stop-reminders.slice.js";
import { show, showMissing, showError, openLinkedPart, root } from "./page.screen.js";

export async function showCommitment(checkId) {
  let card, look, count, together, mine, progress, reminders;
  try {
    [card, look, count, together, mine, progress, reminders] = await Promise.all([readPitchCard(checkId), readPitchLook(checkId), readCommitmentCount(checkId),
      readProgressTogether(checkId), readMyCommitment(checkId), readMyProgress(checkId), readMyReminders(checkId)]);
  } catch (err) { return showMissing(err); }

  const place = MyCommitment(mine, {
    commit: CommitButton(), leave: TakeMeOffButton(), addName: AddMyNameForm({ name: mine.suggestedName }), drop: DropButton(),
    progress: MyProgress(progress, { onTrack: OnTrackButton(), completed: CompletedButton() }),
    reminders: MyReminders(reminders, { form: RemindMeForm(), stop: StopRemindersButton() }),
  });
  show(card.status, PitchCard(card, { count: CommitmentCount(count) + ProgressTogether(together), place }), PageTheme(look));

  const again = { checkId, onDone: () => showCommitment(checkId), onError: showError };
  wireCommit(root(), again);
  wireAddMyName(root(), again);
  wireOnTrack(root(), again);
  wireCompleted(root(), again);
  wireTakeMeOff(root(), again);
  wireDrop(root(), again);
  wireRemindMe(root(), again);
  wireStopReminders(root(), again);
  openLinkedPart();
}
