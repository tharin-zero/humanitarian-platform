import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Volunteers", "Coordinate volunteer profiles and assignments.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
