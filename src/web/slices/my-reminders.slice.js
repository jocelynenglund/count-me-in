// When this person is reminded.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { personId } from "../lib/device.js";
import { esc } from "../lib/format.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/my-reminders`, { personId: personId() }).then((v) => record("myReminders", v));

/** What was chosen, or a way to choose (view: myReminders). `slots`: form (RemindMeForm), stop (StopRemindersButton); `open` shows the form at once. */
export function MyReminders(v, slots = {}) {
  if (v.status === "none") return `<div class="c" data-component="MyReminders"></div>`;
  if (v.status === "on") return `<div class="stack" id="remind" data-component="MyReminders"><p class="ask">We remind you ${v.howOften === "every day" ? "every day" : `every ${esc(v.day)}`} at ${esc(v.time)}</p>
      <details${slots.open ? " open" : ""}><summary>Change it</summary>${slots.form ?? ""}</details>${slots.stop ?? ""}</div>`;
  return `<details id="remind" data-component="MyReminders"${slots.open ? " open" : ""}><summary>Remind me</summary>${slots.form ?? ""}</details>`;
}
