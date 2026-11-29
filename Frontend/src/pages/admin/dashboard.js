import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Administration", "Administrative overview.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
