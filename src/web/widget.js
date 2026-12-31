// For pages that show a check with "Copy widget": makes each frame as tall as what's in it. Without it the frame scrolls.
(() => {
  const home = new URL(document.currentScript.src).origin;
  addEventListener("message", (e) => {
    if (e.origin !== home || e.data?.type !== "countmein:height" || !(e.data.height > 0)) return;
    for (const frame of document.querySelectorAll("iframe")) if (frame.contentWindow === e.source) frame.style.height = `${Math.min(e.data.height, 2000)}px`;
  });
})();
