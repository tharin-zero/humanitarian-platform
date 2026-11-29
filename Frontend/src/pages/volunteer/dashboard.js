import { createPlaceholderPage } from "../pageFactory.js";
const page = createPlaceholderPage("Volunteer dashboard", "Volunteer profile and activity overview.");
export const render = page.render;
export const init = page.init;
export const destroy = page.destroy;
