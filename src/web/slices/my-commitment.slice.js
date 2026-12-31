// Where this device stands: open, interested, committed or closed. Adds the name to prefill.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { personId, nameFor } from "../lib/device.js";
import { esc } from "../lib/format.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/my-commitment`, { personId: personId() }).then((v) => record("myCommitment", { ...v, suggestedName: nameFor(checkId) }));

/** This device's commitment (view: myCommitment). `slots` are already drawn: commit (CommitButton), addName (AddMyNameForm, only
 * without a name), progress (MyProgress), reminders (MyReminders), leave (TakeMeOffButton) and drop (DropButton).
 * With `count` (CommitmentMeter, on the card) it is a strip: one line with the count and the button, or where you stand. The rest shows when you press it, or while `open`,
 * in three tabs: Progress, Remind me, You. */
export function MyCommitment(v, slots = {}) {
  const err = `<p class="err" hidden></p>`;
  const fold = (state, more) => `<details class="fold" data-component="MyCommitment"${slots.open ? " open" : ""}><summary>${slots.count}<span class="state">${state}</span></summary>
        <div class="more">${more}</div></details>`;
  const tab = (id, name, part, first) => `<input type="radio" name="tab" id="tab-${id}"${first ? " checked" : ""}><label for="tab-${id}">${name}</label><div class="pane">${part}</div>`;
  if (slots.count && v.status === "committed") return fold("Committed", `${err}<div class="tabs">${tab("progress", "Progress", slots.progress ?? "", true)}
        ${tab("remind", "Remind me", slots.reminders ?? "")}
        ${tab("you", "You", `<p class="ask">You've committed${v.name ? ", " + esc(v.name) : ""}</p>${v.name ? "" : slots.addName ?? ""}${slots.drop ?? ""}`)}</div>`);
  if (slots.count && v.status === "interested") return fold("Commit?", `<p class="ask">You were interested, and now it's a commitment. Do you commit?</p>${err}
        ${slots.commit ?? ""}
        ${slots.leave ?? ""}`);
  if (slots.count) return `<div class="fold" data-component="MyCommitment">${slots.count}${v.status === "closed" ? "" : `${slots.commit ?? ""}${err}`}</div>`;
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
