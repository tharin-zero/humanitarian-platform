import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Coordinator dashboard", "Coordination workspace for active humanitarian operations.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
