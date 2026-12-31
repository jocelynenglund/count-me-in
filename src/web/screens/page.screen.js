// The page shell the screens draw into: the one place that puts HTML on the page.
import { Missing } from "./page.chrome.js";

const app = () => document.getElementById("app");

/** Draw a screen. `screen` and `theme` are the body hooks poster.css styles by. */
export function show(screen, html, theme = "calm") {
  document.body.dataset.screen = screen;
  document.body.dataset.theme = theme;
  const tab = app().querySelector?.('input[name="tab"]:checked')?.id; // drawn again after a press: stay on the same tab
  app().innerHTML = html;
  const same = tab && document.getElementById(tab);
  if (same) same.checked = true;
}

export const showMissing = (err) => show("closed", Missing(err));

/** The refusal, exactly as it came; `part` names the spot when a page has more than one. */
export function showError(msg, part) {
  const el = app().querySelector(part ? `.err[data-err="${part}"]` : ".err");
  if (el) { el.textContent = msg; el.hidden = !msg; }
}

/** Arriving at a part of the page (#remind, from the card): open it and bring it into view. */
export function openLinkedPart() {
  if (!new URLSearchParams(location.hash.slice(1)).has("remind")) return;
  const part = app().querySelector("#remind");
  if (!part) return;
  part.setAttribute("open", "");
  part.scrollIntoView?.({ block: "center" });
}

/** Buttons that copy a link (data-copy). */
export function wireCopyButtons() {
  app().querySelectorAll("[data-copy]").forEach((b) => b.addEventListener("click", async () => {
    try { await navigator.clipboard.writeText(b.dataset.copy); b.textContent = "Copied"; } catch { prompt("Copy this link", b.dataset.copy); }
  }));
}


/** The page the screens draw into, for slices to wire their controls on. */
export const root = app;
