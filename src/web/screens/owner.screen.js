// /?c=<id>&owner#k=<key> : how it's going, and closing it (owner). The key stays in the fragment
// (so it never reaches a server log) and on this device. Always the calm look: the look picked here is the pitch's.
export const screen = "Owner page";
import { read as readOwnerProgress, OwnerProgress } from "../slices/owner-progress.slice.js";
import { read as readSignupsPerDay, SignupsChart } from "../slices/signups-per-day.slice.js";
import { read as readWhosIn, WhosInList } from "../slices/whos-in.slice.js";
import { read as readReachablePeople, CopyEmailsButton, wire as wireCopyEmails } from "../slices/reachable-people.slice.js";
import { read as readClosingDate } from "../slices/closing-date.slice.js";
import { ClosingDateField, wire as wireClosingDate } from "../slices/change-closing-date.slice.js";
import { read as readCloseState, CloseState } from "../slices/close-state.slice.js";
import { CloseButton, wire as wireClose } from "../slices/close-interest-check.slice.js";
import { read as readCheckLookChoices } from "../slices/check-look-choices.slice.js";
import { LookPicker, wire as wireChooseTheme } from "../slices/choose-theme.slice.js";
import { read as readShareLinks, ShareBox } from "../slices/share-links.slice.js";
import { read as readWhoHasCommitted, WhoHasCommitted } from "../slices/who-has-committed.slice.js";
import { TurnIntoCommitmentButton, wire as wireTurn } from "../slices/turn-into-a-commitment.slice.js";
import { read as readCommitmentMeter, CommitmentMeter } from "../slices/commitment-meter.slice.js";
import { ownerKeyFor } from "../lib/device.js";
import { TopBar, Tabs } from "./page.chrome.js";
import { show, showMissing, showError, wireCopyButtons, root } from "./page.screen.js";
import { showPitch } from "./pitch.screen.js";

export async function showOwner(checkId) {
  const ownerKey = ownerKeyFor(checkId);
  let progress, meter, chart, people, committed, reachable, closing, closed, looks;
  try {
    [progress, meter, chart, people, committed, reachable, closing, closed, looks] = await Promise.all([
      readOwnerProgress(checkId, ownerKey), readCommitmentMeter(checkId), readSignupsPerDay(checkId, ownerKey), readWhosIn(checkId, ownerKey), readWhoHasCommitted(checkId, ownerKey), readReachablePeople(checkId, ownerKey),
      readClosingDate(checkId, ownerKey), readCloseState(checkId, ownerKey), readCheckLookChoices(checkId),
    ]);
  } catch (err) { return err.status === 403 ? showPitch(checkId) : showMissing(err); }
  const links = readShareLinks(checkId);

  show("owner", `${TopBar("How it's going", `<span class="acid">Private</span>`)}
    <main class="body">
      ${OwnerProgress(progress, { meter: committed.commitment ? CommitmentMeter(meter) : "" })}
      ${SignupsChart(chart)}
      <p class="err" hidden></p>
      ${Tabs([
        { id: "share", name: "Share", part: ShareBox(links) },
        { id: "people", name: "People", part: WhoHasCommitted(committed) + WhosInList(people) + CopyEmailsButton(reachable) },
        { id: "settings", name: "Settings", part: ClosingDateField(closing) + LookPicker(looks) + (committed.commitment ? "" : TurnIntoCommitmentButton()) + CloseState(closed, { close: CloseButton() }) },
      ])}
    </main>`);

  const again = { checkId, ownerKey, onDone: () => showOwner(checkId), onError: showError };
  wireCopyEmails(root(), { people: reachable.people });
  wireClosingDate(root(), again);
  wireChooseTheme(root(), again);
  wireCopyButtons();
  wireClose(root(), again);
  wireTurn(root(), again);
}
