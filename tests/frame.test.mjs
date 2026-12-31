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

test("opened on its own, it tells nobody", () => {
  globalThis.window = {}; window.parent = window;
  globalThis.ResizeObserver = class { constructor() { assert.fail("watched its height"); } };
  tellHeight({});
});

test("the height is only told once there is a check to show", () => {
  assert.match(web("embed.mjs"), /if \(await showEmbed\([^;]*\) tellHeight\(/);
});

test("only itsybit.se pages may frame the check; nobody may frame the other pages", () => {
  const [site, embed] = web("web.config").split('<location path="embed.html">');
  assert.match(site, /name="Content-Security-Policy" value="frame-ancestors 'none'"/);
  assert.match(embed, /<remove name="Content-Security-Policy" \/>\s*<add name="Content-Security-Policy" value="frame-ancestors https:\/\/itsybit\.se https:\/\/\*\.itsybit\.se" \/>/);
});
