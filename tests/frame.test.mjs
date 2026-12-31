// The promises embed.html makes to the pages that frame it. learn.itsybit.se/evestack relies on them.
import { test } from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { tellHeight } from "../src/web/lib/frame.js";

const web = (f) => readFileSync(new URL(`../src/web/${f}`, import.meta.url), "utf8");

test("the frame tells the page around it its height, each time it changes", () => {
  const sent = []; let changed; let height = 311.2;
  globalThis.window = { parent: { postMessage: (m, to) => sent.push([m, to]) } };
  globalThis.ResizeObserver = class { constructor(fn) { changed = fn; } observe() { changed(); } };
  tellHeight({ getBoundingClientRect: () => ({ height }) });
  height = 180; changed();
  assert.deepEqual(sent, [[{ type: "countmein:height", height: 312 }, "*"], [{ type: "countmein:height", height: 180 }, "*"]]);
});

test("the first height goes out even when the browser isn't drawing the frame, and once", () => {
  const sent = []; let changed;
  globalThis.window = { parent: { postMessage: (m) => sent.push(m.height) } };
  globalThis.ResizeObserver = class { constructor(fn) { changed = fn; } observe() {} };
  tellHeight({ getBoundingClientRect: () => ({ height: 379 }) });
  assert.deepEqual(sent, [379]);
  changed();
  assert.deepEqual(sent, [379], "the same height again");
});

test("a frame that isn't laid out tells no height", () => {
  const sent = [];
  globalThis.window = { parent: { postMessage: (m) => sent.push(m) } };
  globalThis.ResizeObserver = class { observe() {} };
  tellHeight({ getBoundingClientRect: () => ({ height: 0 }) });
  assert.deepEqual(sent, []);
});

test("opened on its own, it tells nobody", () => {
  globalThis.window = {}; window.parent = window;
  globalThis.ResizeObserver = class { constructor() { assert.fail("watched its height"); } };
  tellHeight({});
});

test("the height is only told once there is a check to show", () => {
  assert.match(web("embed.mjs"), /if \(await showEmbed\([^;]*\) tellHeight\(/);
});

test("any page may frame the check; nobody may frame the other pages", () => {
  const [site, embed] = web("web.config").split('<location path="embed.html">');
  assert.match(site, /name="Content-Security-Policy" value="frame-ancestors 'none'"/);
  assert.match(embed, /<remove name="Content-Security-Policy" \/>\s*<add name="Content-Security-Policy" value="frame-ancestors \*" \/>/);
});

test("widget.js sizes the frame that told its height, and listens to nobody else", () => {
  let hear; const mine = { contentWindow: {}, style: {} }, other = { contentWindow: {}, style: {} };
  new Function("document", "addEventListener", web("widget.js"))(
    { currentScript: { src: "https://countmein.itsybit.se/widget.js" }, querySelectorAll: () => [other, mine] }, (kind, fn) => { if (kind === "message") hear = fn; });
  hear({ origin: "https://evil.example", source: mine.contentWindow, data: { type: "countmein:height", height: 9 } });
  assert.equal(mine.style.height, undefined);
  hear({ origin: "https://countmein.itsybit.se", source: mine.contentWindow, data: { type: "countmein:height", height: 240 } });
  assert.deepEqual([mine.style.height, other.style.height], ["240px", undefined]);
});

test("pressed open, the strip says so, and says so again when only that changes", () => {
  const sent = []; let changed; let open = null;
  globalThis.window = { parent: { postMessage: (m) => sent.push(m) } };
  globalThis.ResizeObserver = class { constructor(fn) { changed = fn; } observe() {} };
  tellHeight({ getBoundingClientRect: () => ({ height: 44 }), querySelector: () => open });
  open = {}; changed();
  assert.deepEqual(sent, [{ type: "countmein:height", height: 44 }, { type: "countmein:height", height: 44, open: true }]);
});
