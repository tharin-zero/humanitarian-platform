import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("My assistance requests", "Create and track your assistance requests.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
