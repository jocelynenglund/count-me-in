// The way from the card to the reminders. A browser won't let a page in a frame ask for notifications, so they are chosen on the full page.
import { record } from "../lib/loaded.js";
import { esc } from "../lib/format.js";

export const read = (checkId) => record("remindersLink", { href: `./?c=${encodeURIComponent(checkId)}#remind` });

export const RemindersLink = (v) => `<a class="link" data-component="RemindersLink" href="${esc(v.href)}" target="_blank">Remind me</a>`;
