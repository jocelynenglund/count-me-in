// Command slice: remind me. Asks the browser for notifications, POSTs what was chosen, the form, and the wiring.
import { req } from "../lib/api.js";
import * as device from "../lib/device.js";

const DAYS = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

export async function send(checkId, { howOften, day, time }) {
  const subscription = await device.notificationAddress(async () => (await req("GET", "/push-key")).publicKey);
  const timeZone = Intl.DateTimeFormat().resolvedOptions().timeZone;
  return req("POST", `/checks/${encodeURIComponent(checkId)}/reminders`, { body: { personId: device.personId(), howOften, day, time, timeZone, subscription } });
}

/** When to be reminded. One list: every day, or every week on a day. `chosen` is what was picked on the card; `away`: this is the card. */
export const RemindMeForm = ({ when = "Sunday", time = "19:00" } = {}, { away = false } = {}) => `<form class="stack" id="remindme" data-component="RemindMeForm" novalidate>
      <div class="row">
        <label class="field"><span>When</span><select class="in" name="when">${DAYS.map((d) => `<option value="${d}"${d === when ? " selected" : ""}>${d}s</option>`).join("")}<option value="every day"${when === "every day" ? " selected" : ""}>Every day</option></select></label>
        <label class="field"><span>Time</span><input class="in" name="time" type="time" value="${time}" required></label>
      </div>
      <p class="hint">A notification from this browser, no email. It asks if you've completed it or are on track.${away ? " The last step is on countmein.itsybit.se, in a new tab." : ""}</p>
      <p class="err" data-err="reminders" hidden></p>
      <button class="ghost" type="submit">Remind me</button>
    </form>`;

/** What the card sent along in the address: { when, time }, or nothing usable. */
export function chosenOnCard(hash) {
  const [when, time] = (new URLSearchParams(hash.replace(/^#/, "")).get("remind") ?? "").split(",");
  return (when === "every day" || DAYS.includes(when)) && /^([01]\d|2[0-3]):[0-5]\d$/.test(time ?? "") ? { when, time } : undefined;
}

/** `away`: on a card in another page. Browsers won't let it ask for notifications, so the choice goes along to the full page. */
export function wire(root, { checkId, onDone, onError, away = false }) {
  root.querySelector("#remindme")?.addEventListener("submit", async (e) => {
    e.preventDefault();
    const f = new FormData(e.target);
    const when = f.get("when");
    if (away) return void device.openFullPage(checkId, `remind=${encodeURIComponent(`${when},${f.get("time")}`)}`);
    const button = e.target.querySelector(".ghost");
    button.disabled = true;
    try { await send(checkId, { howOften: when === "every day" ? when : "every week", day: when === "every day" ? undefined : when, time: f.get("time") }); onDone(); }
    catch (err) { button.disabled = false; onError(err.message, "reminders"); }
  });
}
