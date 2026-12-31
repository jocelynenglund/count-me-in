// embed.html?c=<id> when it is a commitment: committing and how it goes, inside another page.
export const screen = "Embedded commitment";
import { read as readCommitmentCount, CommitmentCount } from "../slices/commitment-count.slice.js";
import { read as readProgressTogether, ProgressTogether } from "../slices/progress-together.slice.js";
import { read as readMyCommitment, MyCommitment } from "../slices/my-commitment.slice.js";
import { read as readMyProgress, MyProgress } from "../slices/my-progress.slice.js";
import { read as readRemindersLink, RemindersLink } from "../slices/reminders-link.slice.js";
import { CommitButton, wire as wireCommit } from "../slices/commit.slice.js";
import { AddMyNameForm, wire as wireAddMyName } from "../slices/add-my-name.slice.js";
import { OnTrackButton, wire as wireOnTrack } from "../slices/mark-on-track.slice.js";
import { CompletedButton, wire as wireCompleted } from "../slices/mark-completed.slice.js";
import { TakeMeOffButton, wire as wireTakeMeOff } from "../slices/change-my-mind.slice.js";
import { DropButton, wire as wireDrop } from "../slices/drop-my-commitment.slice.js";
import { Missing } from "./page.chrome.js";
import { show, showError, root } from "./page.screen.js";

/** Resolves to whether there was a commitment to show. */
export async function showCommitmentCard(checkId) {
  let count, together, mine, progress;
  try { [count, together, mine, progress] = await Promise.all([readCommitmentCount(checkId), readProgressTogether(checkId), readMyCommitment(checkId), readMyProgress(checkId)]); }
  catch (err) { show("embed", Missing(err), "calm"); return false; }

  const place = MyCommitment(mine, {
    commit: CommitButton(), leave: TakeMeOffButton(), addName: AddMyNameForm({ name: mine.suggestedName }), drop: DropButton(),
    progress: MyProgress(progress, { onTrack: OnTrackButton(), completed: CompletedButton() }),
    reminders: RemindersLink(readRemindersLink(checkId)),
  });
  show("embed", CommitmentCount(count) + ProgressTogether(together) + place, "calm");

  const again = { checkId, onDone: () => showCommitmentCard(checkId), onError: showError };
  wireCommit(root(), again);
  wireAddMyName(root(), again);
  wireOnTrack(root(), again);
  wireCompleted(root(), again);
  wireTakeMeOff(root(), again);
  wireDrop(root(), again);
  return true;
}
