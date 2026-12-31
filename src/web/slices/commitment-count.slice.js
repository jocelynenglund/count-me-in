// How many have committed, against the goal, and how many more are interested.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { meter } from "../lib/format.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/commitment-count`).then((v) => record("commitmentCount", v));

/** The number and the meter; the interested only when there are any (view: commitmentCount). */
export function CommitmentCount(v) {
  return `<div class="c" data-component="CommitmentCount"><div class="num">${v.committed}<small>/${v.goal} committed</small></div>
      ${meter({ ...v, count: v.committed })}
      ${v.interested ? `<p class="hint">${v.interested} more ${v.interested === 1 ? "is" : "are"} interested</p>` : ""}</div>`;
}
