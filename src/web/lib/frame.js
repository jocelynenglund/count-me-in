// Tells the page around the iframe how tall the content is, each time it changes:
//   { type: "countmein:height", height: 312 }
// Sent to any parent ("*"): a height says nothing about anyone.
export function tellHeight(el) {
  if (window.parent === window) return;
  new ResizeObserver(() => window.parent.postMessage({ type: "countmein:height", height: Math.ceil(el.getBoundingClientRect().height) }, "*")).observe(el);
}
