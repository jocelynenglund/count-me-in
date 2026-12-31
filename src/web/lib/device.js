// What this device remembers (localStorage): who it is, the owner keys of the checks it started,
// the name to prefill. Nothing about the checks themselves.
import { newId } from "./api.js";

// A browser can refuse storage to a card on someone else's site: then it is remembered until the page closes.
const memory = new Map();
const get = (k) => { try { return localStorage.getItem(k) ?? memory.get(k) ?? null; } catch { return memory.get(k) ?? null; } };
const set = (k, v) => { try { localStorage.setItem(k, v); } catch { memory.set(k, v); } };

/** This device's id; made once. */
export function personId() {
  let id = get("cmi_person");
  if (!id) { id = newId(16); set("cmi_person", id); }
  return id;
}

/** Arriving from the old prototype.itsybit.se address: it hands over this device's id (#p=). */
export function adoptHandover() {
  const p = new URLSearchParams(location.hash.slice(1)).get("p");
  if (p && /^[a-z0-9]{8,64}$/.test(p) && !get("cmi_person")) set("cmi_person", p);
}

/** The check's own page in a new tab, as the same person: on someone else's site a browser may give the card a memory of its own. */
export const openFullPage = (checkId, hash) => window.open(new URL(`./?c=${encodeURIComponent(checkId)}#${hash}&p=${personId()}`, location.href).href, "_blank", "noopener");

const onIPhone = () => /iPhone|iPad|iPod/.test(navigator.userAgent ?? "");

/**
 * This browser's address for notifications (a push subscription); asks for permission first. `publicKey` fetches the server's key.
 * Throws a sentence to show when it can't: said no, not supported, or an iPhone where the page isn't on the home screen yet.
 */
export async function notificationAddress(publicKey) {
  if (!("serviceWorker" in navigator) || !("PushManager" in globalThis) || !("Notification" in globalThis)) {
    if (!onIPhone()) throw new Error("This browser can't show notifications. Try another one.");
    // The page on the home screen starts with an empty memory, so the address carries who you are (adoptHandover reads it there).
    history.replaceState(null, "", `${location.pathname}${location.search}#p=${personId()}`);
    throw new Error("On iPhone, put this page on your home screen first: tap Share, then Add to Home Screen. Open it from there and choose again.");
  }
  if ((await Notification.requestPermission()) !== "granted") throw new Error("Notifications are off for this page. Allow them in the browser's settings, then try again.");
  const key = await publicKey();
  const reg = await navigator.serviceWorker.register("sw.js");
  await navigator.serviceWorker.ready;
  const bytes = Uint8Array.from(atob(key.replace(/-/g, "+").replace(/_/g, "/")), (c) => c.charCodeAt(0));
  try { return (await reg.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: bytes })).toJSON(); }
  catch { throw new Error("The browser wouldn't turn on notifications. Try again in a moment."); }
}

export const rememberOwnerKey = (checkId, key) => set(`cmi_owner_${checkId}`, key);

/** The owner key for a check: from the link's fragment (#k=, which is kept), else the stored one. */
export function ownerKeyFor(checkId) {
  const fromHash = new URLSearchParams(location.hash.slice(1)).get("k");
  if (fromHash) rememberOwnerKey(checkId, fromHash);
  return fromHash || get(`cmi_owner_${checkId}`) || undefined;
}

/** Every owner link this device holds: [{checkId, ownerKey}]. */
export function ownerLinks() {
  const links = [];
  try {
    for (let i = 0; i < localStorage.length; i++) {
      const k = localStorage.key(i);
      if (k?.startsWith("cmi_owner_")) links.push({ checkId: k.slice(10), ownerKey: localStorage.getItem(k) });
    }
  } catch {}
  return links;
}

export const nameFor = (checkId) => get(`cmi_name_${checkId}`) || get("cmi_lastname") || "";
export const rememberName = (checkId, name) => { set(`cmi_name_${checkId}`, name); set("cmi_lastname", name); };
