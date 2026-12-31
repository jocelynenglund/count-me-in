// embed.html?c=<id> : the count and a button to be in, for an iframe on another page.
// A page of its own, not a mode of index.html, so web.config can say who may frame it
// without also letting them frame the owner page.
import { showEmbed } from "./screens/embed.screen.js";
import { tellHeight, closeOnRequest } from "./lib/frame.js";

// Only a check that could be drawn announces itself: a page that waits for the first message
// before showing the frame keeps its own link when there is nothing to show.
const app = document.getElementById("app");
closeOnRequest(app);
if (await showEmbed(new URLSearchParams(location.search).get("c") ?? "")) tellHeight(app);
