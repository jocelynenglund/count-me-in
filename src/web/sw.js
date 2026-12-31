// Shows a reminder and opens its page. It caches nothing and answers no requests: the pages always come from the server.
self.addEventListener("install", () => self.skipWaiting());
self.addEventListener("activate", (e) => e.waitUntil(self.clients.claim()));

self.addEventListener("push", (e) => {
  let note = {};
  try { note = e.data?.json() ?? {}; } catch {}
  const url = typeof note.url === "string" && /^\/\?c=[\w-]+$/.test(note.url) ? note.url : "/";
  e.waitUntil(self.registration.showNotification(note.title || "Count me in", {
    body: note.body || "Have you completed it, or are you on track?", icon: "/icon-192.png", tag: url, data: { url },
  }));
});

// Tapping it opens the page, where the two answers are ready. A tab already on that page is loaded again, so it shows today's answer.
self.addEventListener("notificationclick", (e) => {
  e.notification.close();
  const url = new URL(e.notification.data?.url ?? "/", self.location.origin).href;
  e.waitUntil((async () => {
    const tabs = await self.clients.matchAll({ type: "window", includeUncontrolled: true });
    const open = tabs.find((t) => t.url.split("#")[0] === url);
    if (!open) return self.clients.openWindow(url);
    await open.focus();
    return open.navigate(url).catch(() => self.clients.openWindow(url));
  })());
});
