import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Assistance requests", "Review and coordinate incoming assistance requests.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
