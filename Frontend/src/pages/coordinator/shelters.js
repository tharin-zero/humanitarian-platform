import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Shelters", "Manage shelter capacity and availability.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
