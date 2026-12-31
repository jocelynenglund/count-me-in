// Tells the page around the iframe how tall the content is, each time it changes:
//   { type: "countmein:height", height: 312 }
// Sent to any parent ("*"): a height says nothing about anyone.
// The first one goes out at once: a ResizeObserver stays quiet in a frame the browser isn't drawing
// (off-screen or hidden), and a page may keep it hidden until it hears from us.
export function tellHeight(el) {
  if (window.parent === window) return;
  let last = 0; // a frame that isn't laid out (display: none) measures 0, which is no height to tell
  const tell = () => {
    const height = Math.ceil(el.getBoundingClientRect().height);
    if (height && height !== last) window.parent.postMessage({ type: "countmein:height", height: (last = height) }, "*");
  };
  tell();
  new ResizeObserver(tell).observe(el);
}
