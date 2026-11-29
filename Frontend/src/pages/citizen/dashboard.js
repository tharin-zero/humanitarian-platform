import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Citizen dashboard", "Overview and entry point for citizen services.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
