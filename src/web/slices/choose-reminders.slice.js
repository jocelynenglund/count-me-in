// Command slice: remind me. Asks the browser for notifications, POSTs what was chosen, the form, and the wiring.
import { req } from "../lib/api.js";
import * as device from "../lib/device.js";

const DAYS = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

export async function send(checkId, { howOften, day, time }) {
  const subscription = await device.notificationAddress(async () => (await req("GET", "/push-key")).publicKey);
  const timeZone = Intl.DateTimeFormat().resolvedOptions().timeZone;
  return req("POST", `/checks/${encodeURIComponent(checkId)}/reminders`, { body: { personId: device.personId(), howOften, day, time, timeZone, subscription } });
}

/** When to be reminded. One list: every day, or every week on a day. */
export const RemindMeForm = () => `<form class="stack" id="remindme" data-component="RemindMeForm" novalidate>
      <div class="row">
        <label class="field"><span>When</span><select class="in" name="when">${DAYS.map((d) => `<option value="${d}"${d === "Sunday" ? " selected" : ""}>${d}s</option>`).join("")}<option value="every day">Every day</option></select></label>
        <label class="field"><span>Time</span><input class="in" name="time" type="time" value="19:00" required></label>
      </div>
      <p class="hint">A notification from this browser, no email. It asks if you've completed it or are on track.</p>
      <p class="err" data-err="reminders" hidden></p>
      <button class="ghost" type="submit">Remind me</button>
    </form>`;

export function wire(root, { checkId, onDone, onError }) {
  root.querySelector("#remindme")?.addEventListener("submit", async (e) => {
    e.preventDefault();
    const f = new FormData(e.target);
    const when = f.get("when");
    const button = e.target.querySelector(".ghost");
    button.disabled = true;
    try { await send(checkId, { howOften: when === "every day" ? when : "every week", day: when === "every day" ? undefined : when, time: f.get("time") }); onDone(); }
    catch (err) { button.disabled = false; onError(err.message, "reminders"); }
  });
}
