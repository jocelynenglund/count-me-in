// How this person is doing: quiet, on track or completed.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { personId } from "../lib/device.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/my-progress`, { personId: personId() }).then((v) => record("myProgress", v));

/** The question a reminder asks, with its two answers. Both stay while on track, so a daily reminder can be answered; none once
 * completed (view: myProgress). `slots`: onTrack (OnTrackButton), completed (CompletedButton). */
export function MyProgress(v, slots = {}) {
  if (v.progress === "none") return `<div class="c" data-component="MyProgress"></div>`;
  if (v.progress === "completed") return `<div class="stack" data-component="MyProgress"><p class="done">You completed it. Well done!</p></div>`;
  return `<div class="stack" data-component="MyProgress"><p class="ask">${v.progress === "on track" ? "You're on track. Completed it?" : "Have you completed it, or are you on track?"}</p>
      <div class="looks">${slots.completed ?? ""} ${slots.onTrack ?? ""}</div></div>`;
}
