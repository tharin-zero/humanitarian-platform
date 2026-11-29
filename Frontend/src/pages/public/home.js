import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Welcome", "The shared frontend foundation is ready. Sign in to continue.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
