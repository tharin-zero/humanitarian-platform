import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("User management", "Manage user roles and access.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
