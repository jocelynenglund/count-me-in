// Command slice: start a commitment. The POST, the button that sends the start form as one, and the wiring.
import { req, newId } from "../lib/api.js";
import * as device from "../lib/device.js";

export async function send({ title, pitch, goal, closesOn, theme }) {
  const checkId = newId();
  const { ownerKey } = await req("POST", "/commitments", { body: { checkId, title, pitch, goal, closesOn } });
  device.rememberOwnerKey(checkId, ownerKey);
  if (theme) await req("POST", `/checks/${encodeURIComponent(checkId)}/theme`, { ownerKey, body: { theme } }).catch(() => {});
  return { checkId, ownerKey };
}

export const StartCommitmentButton = () => `<div class="stack" data-component="StartCommitmentButton"><button class="ghost" id="startcommitment" type="button">Start a commitment instead</button>
      <p class="hint">For something you'll do together: people say "I commit", and can mark themselves on track or completed.</p></div>`;

/** Sends the same form the button sits in. */
export function wire(root, { looks, onDone, onError }) {
  const button = root.querySelector("#startcommitment");
  button?.addEventListener("click", async () => {
    const f = new FormData(root.querySelector("#start"));
    const theme = root.querySelector('.look[aria-pressed="true"]')?.dataset.theme;
    const usual = looks.choices.find((c) => c.picked)?.theme;
    button.disabled = true;
    try { onDone(await send({ title: f.get("title"), pitch: f.get("pitch"), goal: Number(f.get("goal")), closesOn: f.get("closesOn") || undefined, theme: theme === usual ? undefined : theme })); }
    catch (err) { button.disabled = false; onError(err.message); }
  });
}
