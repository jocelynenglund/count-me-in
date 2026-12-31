// Command slice: drop my commitment. The POST, the button that sends it, and the wiring.
import { req } from "../lib/api.js";
import * as device from "../lib/device.js";

export const send = (checkId) => req("POST", `/checks/${encodeURIComponent(checkId)}/drop`, { body: { personId: device.personId() } });

export const DropButton = () => `<button class="link" id="drop" type="button" data-component="DropButton">Changed your mind? Not any more</button>`;

export function wire(root, { checkId, onDone, onError }) {
  const button = root.querySelector("#drop");
  button?.addEventListener("click", async () => {
    button.disabled = true; // one tap, one try: a busy host can take some seconds
    try { await send(checkId); onDone(); } catch (err) { button.disabled = false; onError(err.message); }
  });
}
