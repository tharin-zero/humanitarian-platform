import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Crisis management", "Review and manage crisis events.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
