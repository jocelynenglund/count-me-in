// How many are in, against the goal, and how the meter fills.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { meter, squares } from "../lib/format.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/pitch-count`).then((v) => record("pitchCount", v));

/** The number in, against the goal, and the meter (view: pitchCount). `small`: one square per person, for the card. */
export function PitchCount(v, { small = false } = {}) {
  if (small) return `<div class="count" data-component="PitchCount">${squares(v)}<span>${v.count} of ${v.goal}<span class="word"> ${v.open ? "in" : "were in"}</span></span></div>`;
  return `<div class="c" data-component="PitchCount"><div class="num">${v.count}<small>/${v.goal} ${v.open ? "in" : "were in"}</small></div>
      ${meter(v)}</div>`;
}
