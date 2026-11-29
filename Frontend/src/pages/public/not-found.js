import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Page not found", "The requested route does not exist.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
