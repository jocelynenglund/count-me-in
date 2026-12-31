// Command slice: count me in with one tap, no name asked. The POST, the button that sends it, and the wiring.
import { req } from "../lib/api.js";
import * as device from "../lib/device.js";

export const send = (checkId) => req("POST", `/checks/${encodeURIComponent(checkId)}/tap`, { body: { personId: device.personId() } });

export const OneTapButton = () => `<div class="stack" data-component="OneTapButton"><p class="err" hidden></p><button class="btn" id="tap" type="button">Count me in</button></div>`;

export function wire(root, { checkId, onDone, onError }) {
  const button = root.querySelector("#tap");
  button?.addEventListener("click", async () => {
    button.disabled = true; // one tap, one try: a busy host can take some seconds
    try { await send(checkId); onDone(); } catch (err) { button.disabled = false; onError(err.message); }
  });
}
