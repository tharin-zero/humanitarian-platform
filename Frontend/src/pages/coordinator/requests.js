import { renderRequestList, initRequestList, destroyRequestList } from "./request-list.js";

export function render() {
  return renderRequestList();
}

export async function init() {
  await initRequestList();
}

export function destroy() {
  destroyRequestList();
}
