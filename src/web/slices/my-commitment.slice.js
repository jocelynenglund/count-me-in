// Where this device stands: open, interested, committed or closed. Adds the name to prefill.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { personId, nameFor } from "../lib/device.js";
import { esc } from "../lib/format.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/my-commitment`, { personId: personId() }).then((v) => record("myCommitment", { ...v, suggestedName: nameFor(checkId) }));

/** This device's commitment (view: myCommitment). `slots` are already drawn: commit (CommitButton), addName (AddMyNameForm, only
 * without a name), progress (MyProgress), reminders (MyReminders), leave (TakeMeOffButton) and drop (DropButton).
 * With `count` (CommitmentMeter, on the card) it folds: once you've committed, the rest shows when you press it, or while `open`. */
export function MyCommitment(v, slots = {}) {
  const err = `<p class="err" hidden></p>`;
  if (slots.count && v.status === "committed") return `<details class="fold" data-component="MyCommitment"${slots.open ? " open" : ""}><summary>${slots.count}<span class="state">You've committed${v.name ? ", " + esc(v.name) : ""}</span></summary>
        <div class="more">${err}${slots.progress ?? ""}
        ${v.name ? "" : slots.addName ?? ""}
        ${slots.reminders ?? ""}
        ${slots.drop ?? ""}</div></details>`;
  if (slots.count) return `<div class="fold" data-component="MyCommitment">${slots.count}${v.status === "interested" ? `<p class="ask">You were interested. Do you commit?</p>` : ""}
        ${v.status === "closed" ? "" : `${err}${slots.commit ?? ""}`}
        ${v.status === "interested" ? slots.leave ?? "" : ""}</div>`;
  if (v.status === "open") return `<div class="c" data-component="MyCommitment">${err}${slots.commit ?? ""}</div>`;
  if (v.status === "interested") return `<div class="c" data-component="MyCommitment"><p class="pitch">You were interested, and now it's a commitment. Do you commit?</p>
        ${err}${slots.commit ?? ""}
        ${slots.leave ?? ""}</div>`;
  if (v.status === "committed") return `<div class="c" data-component="MyCommitment"><div class="you"><div class="mid">You've committed${v.name ? ", " + esc(v.name) : ""}</div></div>
        ${err}${v.name ? "" : slots.addName ?? ""}
        ${slots.progress ?? ""}
        ${slots.reminders ?? ""}
        ${slots.drop ?? ""}</div>`;
  return `<div class="c" data-component="MyCommitment"></div>`;
}
