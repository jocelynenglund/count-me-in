// embed.html?c=<id> : the count, counting in and changing your mind, inside another page.
export const screen = "Embedded check";
import { read as readPitchCount, PitchCount } from "../slices/pitch-count.slice.js";
import { read as readMyPlace, MyPlace } from "../slices/my-place.slice.js";
import { CountMeInForm, wire as wireCountMeIn } from "../slices/count-me-in.slice.js";
import { TakeMeOffButton, wire as wireChangeMyMind } from "../slices/change-my-mind.slice.js";
import { Missing } from "./page.chrome.js";
import { show, showError, root } from "./page.screen.js";

/** Resolves to whether there was a check to show. */
export async function showEmbed(checkId) {
  let count, place;
  try { [count, place] = await Promise.all([readPitchCount(checkId), readMyPlace(checkId)]); }
  catch (err) { show("embed", Missing(err), "calm"); return false; }

  const place$ = MyPlace(place, { join: CountMeInForm({ name: place.suggestedName }), takeMeOff: TakeMeOffButton() });
  show("embed", PitchCount(count) + place$, "calm");

  const again = { checkId, onDone: () => showEmbed(checkId), onError: showError };
  wireCountMeIn(root(), again);
  wireChangeMyMind(root(), again);
  return true;
}
