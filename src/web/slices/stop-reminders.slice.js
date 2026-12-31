// Command slice: stop my reminders. The POST, the button that sends it, and the wiring.
import { req } from "../lib/api.js";
import * as device from "../lib/device.js";

export const send = (checkId) => req("POST", `/checks/${encodeURIComponent(checkId)}/reminders/stop`, { body: { personId: device.personId() } });

export const StopRemindersButton = () => `<button class="link" id="stopreminders" type="button" data-component="StopRemindersButton">Stop reminding me</button>`;

export function wire(root, { checkId, onDone, onError }) {
  const button = root.querySelector("#stopreminders");
  button?.addEventListener("click", async () => {
    button.disabled = true; // one tap, one try: a busy host can take some seconds
    try { await send(checkId); onDone(); } catch (err) { button.disabled = false; onError(err.message); }
  });
}
