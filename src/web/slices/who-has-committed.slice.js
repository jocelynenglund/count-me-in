// Owner only (the owner key goes along): who has committed, and how it goes.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { esc } from "../lib/format.js";

export const read = (checkId, ownerKey) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/who-has-committed`, { ownerKey }).then((v) => record("whoHasCommitted", v));

/** The names, with on track or completed beside them; the quiet ones without a word. While it is still an interest check: the way
 * to turn it (view: whoHasCommitted). `slots`: turn (TurnIntoCommitmentButton). */
export function WhoHasCommitted(v, slots = {}) {
  if (!v.commitment) return `<div class="c" data-component="WhoHasCommitted">${slots.turn ?? ""}</div>`;
  if (!v.people.length) return `<p class="pitch" data-component="WhoHasCommitted">Nobody has committed yet. Share the link.</p>`;
  return `<div class="stack" data-component="WhoHasCommitted"><p class="ask">Committed</p><div class="ppl">${v.people.map((p) => `<div>${esc(p.name)}${p.progress === "quiet" ? "" : ` <small>${esc(p.progress)}</small>`}</div>`).join("")}</div></div>`;
}
