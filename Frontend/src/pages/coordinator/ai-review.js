import { aiApi } from "../../api/ai.api.js";
import { requestsApi } from "../../api/requests.api.js";
import { escapeHtml } from "../../utils/dom.js";
import { showToast } from "../../components/feedback/toast.js";
import { renderRequestList, initRequestList, destroyRequestList } from "./request-list.js";
const urgencies=["Low","Medium","High","Critical"];
const date=v=>{const d=new Date(v);return Number.isNaN(d.getTime())?"Unknown":d.toLocaleString();};
function renderRecommendation(x){return `<div class="form-grid"><p class="section-label">Recommendation</p><dl class="detail-grid"><div><dt>Suggested urgency</dt><dd>${escapeHtml(x.suggestedUrgency)}</dd></div><div><dt>Confidence</dt><dd>${escapeHtml(x.confidence)}</dd></div><div><dt>Review status</dt><dd>${escapeHtml(x.decision)}</dd></div><div><dt>Created</dt><dd>${escapeHtml(date(x.createdAt))}</dd></div><div><dt>Final urgency</dt><dd>${escapeHtml(x.finalUrgency??"Not set")}</dd></div><div><dt>Reviewed at</dt><dd>${escapeHtml(x.reviewedAt?date(x.reviewedAt):"Not reviewed")}</dd></div></dl></div><div class="form-grid"><p class="section-label">Assessment rationale</p><p>${escapeHtml(x.rationale)}</p></div>${x.reviewReason?`<div class="form-grid"><p class="section-label">Human review reason</p><p>${escapeHtml(x.reviewReason)}</p></div>`:""}`;}
export function render(params={}){
  if(!params.requestId) return renderRequestList({title:"AI review queue",subtitle:"Requests waiting for urgency review. Open one to run the assessment and record a decision.",queueOnly:true});
  return `<section class="page-heading"><p class="page-heading__eyebrow">Coordination centre</p><a id="back-request" href="#/coordinator/requests">← Request queue</a><h1>AI urgency assessment and human review</h1><p>The recommendation is advisory. An authorized coordinator records the final decision.</p></section><section id="ai-review-content" class="panel"><div class="panel__body"><p class="muted">Loading request and review…</p></div></section>`;
}
export async function init(params={}){
  const id=params.requestId;
  if(!id){await initRequestList({queueOnly:true});return;}
  const host=document.querySelector("#ai-review-content");
  document.querySelector("#back-request").href=`#/coordinator/requests/${encodeURIComponent(id)}`;
  try{
   const request=await requestsApi.getById(id);let review=null;try{review=await aiApi.getLatestReview(id);}catch(e){if(e.status!==404)throw e;}
   const show=()=>{host.innerHTML=`<div class="panel__head"><div><p class="section-label">Request review</p><h2>${escapeHtml(request.title)}</h2><p class="muted">Current request urgency: ${escapeHtml(request.urgency)} · ${escapeHtml(request.peopleAffected)} people affected</p></div></div>
   <div class="panel__body">${review?`<section class="panel"><div class="panel__head"><h3>Latest assessment</h3></div><div class="panel__body">${renderRecommendation(review)}</div></section>`:`<div class="empty-state">No AI review exists for this request yet.</div>`}
   ${!review||review.decision!=="Pending"?`<div class="action-row"><button id="trigger-review" class="button" type="button">${review?"Generate a new assessment":"Run urgency assessment"}</button></div>`:`<section class="panel"><div class="panel__head"><h3>Record human decision</h3></div><div class="panel__body"><form id="human-decision" class="form-grid"><label class="form-field" for="decision"><span>Decision</span><select id="decision" name="decision"><option value="Approved">Approve recommendation</option><option value="Overridden">Override recommendation</option><option value="Rejected">Reject recommendation</option></select></label><label class="form-field" id="final-urgency-field" hidden for="final-urgency"><span>Final urgency</span><select id="final-urgency" name="finalUrgency">${urgencies.map(u=>`<option>${u}</option>`).join("")}</select></label><label class="form-field" for="decision-reason"><span>Reason (required for override)</span><textarea id="decision-reason" name="reason" maxlength="2000"></textarea></label><div class="action-row"><button class="button" type="submit">Save human decision</button></div></form></div></section>`}
   <p class="muted">The current backend classifier is a rule-based placeholder. It uses the number of people affected, assigns fixed confidence 0.5, and does not call an external AI or machine-learning model.</p></div>`;
   const decision=document.querySelector("#decision");decision?.addEventListener("change",()=>{document.querySelector("#final-urgency-field").hidden=decision.value!=="Overridden";});
   document.querySelector("#trigger-review")?.addEventListener("click",async e=>{const b=e.currentTarget;b.disabled=true;b.textContent="Assessing…";try{review=await aiApi.createReview(id);show();showToast("Urgency assessment created","success");}catch(err){showToast(err.message,"error");b.disabled=false;b.textContent="Run urgency assessment";}});
   document.querySelector("#human-decision")?.addEventListener("submit",async e=>{e.preventDefault();const d=new FormData(e.currentTarget);const decision=d.get("decision");const reason=String(d.get("reason")||"").trim();if(decision==="Overridden"&&!reason){showToast("A reason is required when overriding the recommendation.","error");return;}if(!window.confirm(`Submit human decision: ${decision}? This review cannot be changed afterwards.`))return;const b=e.currentTarget.querySelector("button");b.disabled=true;try{review=await aiApi.submitHumanDecision(id,{decision,finalUrgency:decision==="Overridden"?d.get("finalUrgency"):null,reason:reason||null});show();showToast("Human decision recorded","success");}catch(err){showToast(err.message,"error");b.disabled=false;}});
   };
   show();
  }catch(e){host.innerHTML=`<div class="panel__body"><div class="error-message">${escapeHtml(e.message)}</div><div class="action-row"><a class="button button--secondary" href="#/coordinator/requests">Return to request queue</a></div></div>`;}
}
export function destroy(){destroyRequestList();}
