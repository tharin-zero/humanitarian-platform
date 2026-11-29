import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Access denied", "Your account does not have permission to open this page.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
