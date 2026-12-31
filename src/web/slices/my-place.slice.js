// Where this device stands on a check: can join, already in, or it's closed. Adds the name to prefill the form.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";
import { personId, nameFor } from "../lib/device.js";
import { esc } from "../lib/format.js";

export const read = (checkId) =>
  req("GET", `/checks/${encodeURIComponent(checkId)}/views/my-place`, { personId: personId() })
    .then((v) => record("myPlace", { ...v, suggestedName: nameFor(checkId) }));

/**
 * This device's place (view: myPlace): what to count in with when it can-join, "You're in" with a way out
 * when in, nothing when closed. `slots` are the controls, already drawn: join (CountMeInForm or OneTapButton),
 * addName (AddMyNameForm, only while there is no name), takeMeOff (TakeMeOffButton).
 * With `count` (PitchCount, on the card) it folds: once you're in, only the count and "You're in" show until you press it, or while `open`.
 */
export function MyPlace(v, slots = {}) {
  if (slots.count) {
    if (v.status !== "in") return `<div class="fold" data-component="MyPlace">${slots.count}${v.status === "can-join" ? slots.join ?? "" : ""}</div>`;
    return `<details class="fold" data-component="MyPlace"${slots.open ? " open" : ""}><summary>${slots.count}<span class="state">You're in</span></summary>
        <div class="more">${v.name ? `<p class="ask">You're in, ${esc(v.name)}</p>` : ""}<p class="err" hidden></p>
        ${v.name ? "" : slots.addName ?? ""}
        ${slots.takeMeOff ?? ""}</div></details>`;
  }
  if (v.status === "can-join") return `<div class="c" data-component="MyPlace">${slots.join ?? ""}</div>`;
  if (v.status === "in") {
    return `<div class="c" data-component="MyPlace"><div class="you"><div class="mid">You're in${v.name ? ", " + esc(v.name) : ""}</div></div>
        <p class="err" hidden></p>
        ${v.name ? "" : slots.addName ?? ""}
        ${slots.takeMeOff ?? ""}</div>`;
  }
  return `<div class="c" data-component="MyPlace"></div>`;
}
