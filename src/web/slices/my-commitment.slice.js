// Where this device stands: open, interested, committed or closed. Adds the name to prefill.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { personId, nameFor } from "../lib/device.js";
import { esc } from "../lib/format.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/my-commitment`, { personId: personId() }).then((v) => record("myCommitment", { ...v, suggestedName: nameFor(checkId) }));

/** This device's commitment (view: myCommitment). `slots` are already drawn: commit (CommitButton), addName (AddMyNameForm, only
 * without a name), progress (MyProgress), reminders (MyReminders or RemindersLink), leave (TakeMeOffButton) and drop (DropButton). */
export function MyCommitment(v, slots = {}) {
  const err = `<p class="err" hidden></p>`;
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
