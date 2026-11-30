import { escapeHtml } from "../utils/dom.js";
import { showToast } from "../components/feedback/toast.js";

export const esc = escapeHtml;
export const fmtDate = value => { const d = new Date(value); return Number.isNaN(d.getTime()) ? "Unknown" : d.toLocaleString(); };
export const errorHtml = error => `<p class="error-message alert" role="alert">${esc(error?.message || "The operation failed.")}</p>`;
export const loading = text => `<p class="muted">${esc(text || "Loading…")}</p>`;
export const empty = text => `<div class="empty-state">${esc(text || "No records found.")}</div>`;
export const message = (host, text, kind="info") => { host.innerHTML = `<p class="${kind === "error" ? "error-message alert" : "muted"}" role="status">${esc(text)}</p>`; };
export const formValue = (form, name) => new FormData(form).get(name);
export const num = (form, name) => Number(formValue(form, name));
export function disableSubmit(form, disabled) { const b=form.querySelector('[type="submit"]'); if(b) b.disabled=disabled; }
export async function runForm(form, action, success, after) {
  if (form.dataset.busy === "true") return;
  form.dataset.busy="true"; disableSubmit(form,true);
  try { await action(); showToast(success,"success"); await after?.(); }
  catch(error) { showToast(error.message || "Operation failed.","error"); const box=form.querySelector("[data-form-error]"); if(box) box.innerHTML=errorHtml(error); }
  finally { form.dataset.busy="false"; disableSubmit(form,false); }
}
export const panel = (title, body) => `<section class="panel"><div class="panel__head"><h2>${esc(title)}</h2></div><div class="panel__body">${body}</div></section>`;
export const input = (name,label,type="text",required=true,attrs="") => `<label class="form-field"><span>${esc(label)}</span><input name="${esc(name)}" type="${type}" ${required?"required":""} ${attrs}></label>`;
export const textarea = (name,label,required=false,attrs="") => `<label class="form-field"><span>${esc(label)}</span><textarea name="${esc(name)}" ${required?"required":""} ${attrs}></textarea></label>`;
export const select = (name,label,values,selected="") => `<label class="form-field"><span>${esc(label)}</span><select name="${esc(name)}" required>${values.map(v=>`<option value="${esc(v)}" ${v===selected?"selected":""}>${esc(v)}</option>`).join("")}</select></label>`;
export function bindClick(host, selector, handler) { const fn=e=>{const target=e.target.closest(selector);if(target&&host.contains(target))handler(e,target);};host.addEventListener("click",fn);return()=>host.removeEventListener("click",fn); }
