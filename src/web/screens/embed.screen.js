// embed.html?c=<id> : the count, one tap to be in, then a name if you like, inside another page.
export const screen = "Embedded check";
import { read as readPitchCount, PitchCount } from "../slices/pitch-count.slice.js";
import { read as readMyPlace, MyPlace } from "../slices/my-place.slice.js";
import { OneTapButton, wire as wireOneTap } from "../slices/count-me-in-with-one-tap.slice.js";
import { AddMyNameForm, wire as wireAddMyName } from "../slices/add-my-name.slice.js";
import { TakeMeOffButton, wire as wireChangeMyMind } from "../slices/change-my-mind.slice.js";
import { showCommitmentCard } from "./commitment-card.screen.js";
import { Missing } from "./page.chrome.js";
import { show, showError, root } from "./page.screen.js";

/** Resolves to whether there was a check to show. `open`: with the rest unfolded, as after pressing a button in it. */
export async function showEmbed(checkId, open = false) {
  let count, place;
  try { [count, place] = await Promise.all([readPitchCount(checkId), readMyPlace(checkId)]); }
  catch (err) { show("embed", Missing(err), "calm"); return false; }

  if (place.status === "commitment") return showCommitmentCard(checkId);

  show("embed", MyPlace(place, { count: PitchCount(count, { small: true }), open, join: OneTapButton(), addName: AddMyNameForm({ name: place.suggestedName }), takeMeOff: TakeMeOffButton() }), "calm");

  const again = { checkId, onDone: () => showEmbed(checkId, true), onError: showError };
  wireOneTap(root(), again);
  wireAddMyName(root(), again);
  wireChangeMyMind(root(), again);
  return true;
}
