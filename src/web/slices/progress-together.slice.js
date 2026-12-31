// How everyone is doing, in totals.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/progress-together`).then((v) => record("progressTogether", v));

/** On track and completed; nothing while both are 0. The quiet ones are never mentioned (view: progressTogether). */
export function ProgressTogether(v) {
  const parts = [v.onTrack ? `<b>${v.onTrack}</b> on track` : "", v.completed ? `<b>${v.completed}</b> completed` : ""].filter(Boolean);
  return `<div class="c" data-component="ProgressTogether">${parts.length ? `<p class="hint">${parts.join(", ")}</p>` : ""}</div>`;
}
