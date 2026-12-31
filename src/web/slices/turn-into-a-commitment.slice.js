// Command slice (owner): turn the interest check into a commitment. The POST, the button that sends it, and the wiring.
import { req } from "../lib/api.js";

export const send = (checkId, ownerKey) => req("POST", `/checks/${encodeURIComponent(checkId)}/commitment`, { ownerKey });

export const TurnIntoCommitmentButton = () => `<div class="stack" data-component="TurnIntoCommitmentButton"><button class="ghost" id="turn" type="button">Turn it into a commitment</button>
      <p class="hint">People go from "I'd be in" to "I will". Everyone who's in is asked to commit the next time they open the page.</p></div>`;

export function wire(root, { checkId, ownerKey, onDone, onError }) {
  root.querySelector("#turn")?.addEventListener("click", async () => {
    if (!confirm("Turn it into a commitment? Those who are in will be asked to commit. You can't turn it back.")) return;
    try { await send(checkId, ownerKey); onDone(); } catch (err) { onError(err.message); }
  });
}
