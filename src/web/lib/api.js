// The CountMeIn module on the shared itsybit host. HTTP plumbing only: the rules
// live on the server, and the page only shows what its views say.
const LOCAL = location.hostname === "localhost" || location.hostname === "127.0.0.1";
export const API_BASE = LOCAL
  ? "http://localhost:5199/api/countmein"
  : "https://labsapi-hmeva5cfhdfkejhz.westeurope-01.azurewebsites.net/api/countmein";

/** How long to wait before sending again when the host is busy; together just over its 10 s window. */
export const BUSY_WAITS = [3000, 8000];

export async function req(method, path, { body, ownerKey, personId } = {}) {
  const headers = {};
  if (body !== undefined) headers["Content-Type"] = "application/json";
  if (ownerKey) headers["X-Owner-Key"] = ownerKey;
  if (personId) headers["X-Person-Id"] = personId;
  const send = () => fetch(API_BASE + path, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
  let res, data;
  for (const wait of [...BUSY_WAITS, null]) {
    try { res = await send(); } catch { throw new Error("Can't reach it just now. Try again in a moment."); }
    const text = await res.text();
    try { data = text ? JSON.parse(text) : null; } catch { data = null; } // a page instead of an answer: the host is restarting
    // A 429 without a message is the shared host's own limit (60 requests per 10 s from one address, all apps
    // together). It never reached the app, so sending it again is safe. The app's own limit says why, and stands.
    if (res.status !== 429 || data?.error || wait === null) break;
    await new Promise((r) => setTimeout(r, wait));
  }
  if (!res.ok) throw Object.assign(new Error(data?.error || (res.status === 429 ? "It's busy just now. Wait a few seconds and try again." : "That didn't work. Try again in a moment.")), { status: res.status });
  return data;
}

/** A short url-safe random id. */
export const newId = (n = 10) =>
  Array.from(crypto.getRandomValues(new Uint8Array(n)), (b) => "abcdefghijkmnpqrstuvwxyz23456789"[b % 32]).join("");
