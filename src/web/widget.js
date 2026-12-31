// For pages that show a check with "Copy widget". Makes each frame as tall as what's in it, and floats it over the page while it's
// open, so nothing around it moves. Pressing beside it closes it. Without this script the frame scrolls.
(() => {
  const home = new URL(document.currentScript.src).origin;
  const floating = new Map(); // frame -> what keeps its place, and the style it had

  function settle(frame) { // over its place, inside the window
    const { place } = floating.get(frame), at = place.getBoundingClientRect(), room = document.documentElement.clientWidth;
    const width = Math.min(Math.max(at.width, 340), room - 16);
    Object.assign(frame.style, { width: `${width}px`, left: "0px", top: "0px" });
    const from = frame.getBoundingClientRect();
    frame.style.left = `${Math.max(8, Math.min(at.left, room - width - 8)) - from.left}px`;
    frame.style.top = `${at.top - from.top}px`;
  }

  function float(frame) {
    const { width, height } = frame.getBoundingClientRect(), look = getComputedStyle(frame);
    const place = document.createElement("span");
    Object.assign(place.style, { display: look.display === "inline" ? "inline-block" : look.display, width: `${width}px`, height: `${height}px`, margin: look.margin, flex: "none", verticalAlign: look.verticalAlign });
    floating.set(frame, { place, style: frame.style.cssText });
    frame.before(place);
    Object.assign(frame.style, { position: "absolute", margin: "0", maxWidth: "none", zIndex: "2147483000", background: "#fff", borderRadius: "10px", boxShadow: "0 10px 34px #0003, 0 0 0 1px #0002" });
    settle(frame);
  }

  function land(frame) {
    const { place, style } = floating.get(frame);
    floating.delete(frame);
    frame.style.cssText = style;
    place.remove();
  }

  addEventListener("message", (e) => {
    if (e.origin !== home || e.data?.type !== "countmein:height" || !(e.data.height > 0)) return;
    for (const frame of document.querySelectorAll("iframe")) {
      if (frame.contentWindow !== e.source) continue;
      if (e.data.open && !floating.has(frame)) float(frame);
      if (!e.data.open && floating.has(frame)) land(frame);
      frame.style.height = `${Math.min(e.data.height, 2000)}px`;
    }
  });
  addEventListener("resize", () => floating.forEach((_, frame) => settle(frame)));
  addEventListener("pointerdown", () => floating.forEach((_, frame) => frame.contentWindow.postMessage({ type: "countmein:close" }, home)));
})();
