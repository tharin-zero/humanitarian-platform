import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("My assignments", "Review and respond to volunteer assignments.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
