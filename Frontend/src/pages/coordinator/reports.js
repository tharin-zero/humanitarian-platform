import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Reports", "Review operational reports.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
