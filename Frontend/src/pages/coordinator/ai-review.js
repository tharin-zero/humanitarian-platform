import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("AI review", "Review recommendations and record human decisions.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
