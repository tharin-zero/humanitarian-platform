export function render() {
  return `<div class="landing">
    <section class="landing__hero" aria-labelledby="landing-title">
      <p class="landing__eyebrow">Humanitarian Crisis Management Platform</p>
      <h1 id="landing-title">Coordinate crisis response with clear, accountable decisions.</h1>
      <p>Record assistance requests, review urgency with a documented human decision, allocate resources and shelter, and coordinate volunteers in one workspace. The platform supports the response workflow; people remain responsible for the decisions.</p>
      <div class="landing__actions">
        <a class="button" href="#/login">Sign in</a>
        <a class="button button--secondary" href="#/register">Create a Citizen account</a>
      </div>
      <p class="landing__note">Self-registration creates a Citizen account. Other roles are managed through the platform. If you already have an account, sign in to open your workspace.</p>
    </section>

    <section class="landing__section" aria-labelledby="capabilities-title">
      <h2 id="capabilities-title">What the platform does</h2>
      <p>Each capability is tied to a request or a person in the response workflow.</p>
      <div class="feature-grid">
        <article class="feature-card">
          <h3>Assistance requests</h3>
          <p>People affected by a crisis submit a request describing the aid needed and the number of people affected. Citizens can follow their own requests while coordinators review and update status.</p>
        </article>
        <article class="feature-card">
          <h3>Urgency review with human decision</h3>
          <p>A rule-based urgency assessment produces an advisory recommendation. An authorized coordinator records the final decision, including any override and its reason. The recommendation never decides on its own.</p>
        </article>
        <article class="feature-card">
          <h3>Resource and shelter allocation</h3>
          <p>Coordinators maintain resource stock and movement records, shelter availability and capacity, and allocate resources or shelter to a request from the coordination workspace.</p>
        </article>
        <article class="feature-card">
          <h3>Volunteer coordination</h3>
          <p>Volunteers keep a profile and availability up to date and respond to assignments. Coordinators create assignments and verify completed work.</p>
        </article>
        <article class="feature-card">
          <h3>Audit trail</h3>
          <p>Recorded actions can be reviewed so teams can see what changed and who made a decision, including urgency reviews and allocation activity.</p>
        </article>
        <article class="feature-card">
          <h3>Notifications and preferences</h3>
          <p>Notifications keep request updates visible, and users can set email and SMS preferences where a phone number is available.</p>
        </article>
      </div>
    </section>

    <section class="landing__section" aria-labelledby="audience-title">
      <h2 id="audience-title">Who it is for</h2>
      <p>Different roles use the same underlying records from the part of the workflow they are responsible for.</p>
      <div class="audience-grid">
        <article class="feature-card">
          <h3>Citizens and affected people</h3>
          <p>Submit and track assistance requests, maintain a profile, and manage notification preferences.</p>
        </article>
        <article class="feature-card">
          <h3>Coordinators and response teams</h3>
          <p>Review incoming requests, run urgency assessments, record final decisions, allocate resources and shelter, and manage volunteers.</p>
        </article>
        <article class="feature-card">
          <h3>Volunteers</h3>
          <p>Maintain availability and accept or decline assignments as coordination needs change.</p>
        </article>
        <article class="feature-card">
          <h3>Administrators</h3>
          <p>Manage account roles so each person has access to the workspace appropriate for their responsibilities.</p>
        </article>
      </div>
    </section>

    <section class="landing__section" aria-labelledby="coordination-title">
      <h2 id="coordination-title">Built for emergency coordination</h2>
      <p>Crisis events bring requests, decisions, resources, and people together. Keeping them connected helps a response team work from the same information and review actions afterwards. This is a coordination tool, not a substitute for field assessment or emergency services.</p>
    </section>

    <footer class="site-footer-content">
      <p>Humanitarian Crisis Management Platform</p>
      <p>Sign in or create a Citizen account to access a workspace.</p>
    </footer>
  </div>`;
}

export function init() {}

export function destroy() {}
