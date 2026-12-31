// How far everyone has come together: a square per person, coloured by how it goes.
import { req } from "../lib/api.js";
import { record } from "../lib/loaded.js";

export const read = (checkId) => req("GET", `/checks/${encodeURIComponent(checkId)}/views/commitment-meter`).then((v) => record("commitmentMeter", v));

/**
 * The squares, the number, and what the colours mean (view: commitmentMeter). Green completed, purple on track, blue the others
 * who committed: pointing at blue says how many committed in all, never how many are quiet. A big goal gets one bar in the same colours.
 */
export function CommitmentMeter(v) {
  const parts = [["done", v.completed, `${v.completed} completed`], ["track", v.onTrack, `${v.onTrack} on track`],
    ["said", v.committed - v.completed - v.onTrack, `${v.committed} committed`], ["", Math.max(0, v.goal - v.committed), `The goal is ${v.goal}`]].filter(([, n]) => n > 0);
  const said = parts.filter(([kind]) => kind).map(([, , label]) => label).join(", ") || "nobody yet";
  const drawn = v.goal > 60
    ? `<div class="bar" role="img" aria-label="Goal ${v.goal}: ${said}">${parts.map(([kind, n, label]) => `<b class="${kind}" style="flex:${n}" title="${label}"></b>`).join("")}</div>`
    : `<div class="squares" role="img" aria-label="Goal ${v.goal}: ${said}">${parts.map(([kind, n, label]) => `<b class="${kind}" title="${label}"></b>`.repeat(n)).join("")}</div>`;
  const legend = parts.filter(([kind]) => kind === "done" || kind === "track").map(([kind, , label]) => `<span><i class="${kind}"></i>${label}</span>`);
  if (v.interested) legend.push(`<span>${v.interested} more interested</span>`);
  return `<div class="count" data-component="CommitmentMeter">${drawn}<span><b>${v.committed}</b> of ${v.goal} committed</span>${legend.length ? `<div class="legend">${legend.join(" ")}</div>` : ""}</div>`;
}
