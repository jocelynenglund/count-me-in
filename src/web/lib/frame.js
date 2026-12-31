// Tells the page around the iframe how tall the content is, each time it changes:
//   { type: "countmein:height", height: 312, open: true }
// `open` is there while the strip is pressed open: widget.js then floats the frame over the page instead of pushing the page down.
// Sent to any parent ("*"): a height says nothing about anyone.
// The first one goes out at once: a ResizeObserver stays quiet in a frame the browser isn't drawing
// (off-screen or hidden), and a page may keep it hidden until it hears from us.
export function tellHeight(el) {
  if (window.parent === window) return;
  let last = ""; // a frame that isn't laid out (display: none) measures 0, which is no height to tell
  const tell = () => {
    const height = Math.ceil(el.getBoundingClientRect().height);
    const now = { type: "countmein:height", height, ...(el.querySelector?.("details.fold[open]") && { open: true }) };
    if (!height || JSON.stringify(now) === last) return;
    last = JSON.stringify(now);
    window.parent.postMessage(now, "*");
  };
  tell();
  new ResizeObserver(tell).observe(el);
}

/** Close the opened strip: on Escape, and when the page around it says someone pressed beside it. */
export function closeOnRequest(el) {
  const close = () => { const fold = el.querySelector("details.fold[open]"); if (fold) fold.open = false; return fold; };
  window.addEventListener("message", (e) => { if (e.source === window.parent && e.data?.type === "countmein:close") close(); });
  document.addEventListener("keydown", (e) => { if (e.key === "Escape") close()?.querySelector("summary").focus(); });
}
