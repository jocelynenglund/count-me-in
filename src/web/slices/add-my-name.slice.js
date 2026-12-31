// Command slice: add my name, once you're in. The POST, the small form that sends it, and the wiring.
import { req } from "../lib/api.js";
import * as device from "../lib/device.js";
import { esc } from "../lib/format.js";

export async function send(checkId, name) {
  await req("POST", `/checks/${encodeURIComponent(checkId)}/name`, { body: { personId: device.personId(), name } });
  device.rememberName(checkId, name);
}

/** The box for a name. `name` is the one this device remembers (passed in; no view). */
export function AddMyNameForm({ name = "" } = {}) {
  return `<form id="myname" class="field" data-component="AddMyNameForm" novalidate>
          <label for="myname-in"><span>Your name <small>(optional)</small></span></label>
          <div class="dateline"><input class="in" id="myname-in" name="name" maxlength="60" value="${esc(name)}" autocomplete="given-name"><button class="look" type="submit">Add</button></div>
        </form>`;
}

export function wire(root, { checkId, onDone, onError }) {
  root.querySelector("#myname")?.addEventListener("submit", async (e) => {
    e.preventDefault();
    const button = e.target.querySelector(".look");
    button.disabled = true;
    try { await send(checkId, String(new FormData(e.target).get("name") ?? "").trim()); onDone(); }
    catch (err) { button.disabled = false; onError(err.message); }
  });
}
