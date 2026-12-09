import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="shell">
      <header class="topbar">
        <a class="brand" routerLink="">
          <span class="brand-mark">ARMS</span>
          <span class="brand-text">
            <strong>ARMS</strong>
            <small>Recruitment pipeline, funnel and retention, in C#</small>
          </span>
        </a>
        <nav class="nav">
          <a routerLink="" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Overview</a>
          <a routerLink="pipeline" routerLinkActive="active">Pipeline</a>
          <a routerLink="funnel" routerLinkActive="active">Funnel</a>
          <a routerLink="time-to-fill" routerLinkActive="active">Time to fill</a>
          <a routerLink="retention" routerLinkActive="active">Retention</a>
        </nav>
      </header>
      <main class="page"><router-outlet /></main>
      <footer class="footer">
        <p>Portfolio demo. The agency, candidates and jobs are invented sample data.</p>
        <p><a href="https://github.com/HebaSheikh/ARMS" target="_blank" rel="noreferrer">Source on GitHub</a> · <a href="https://hebasheikh.github.io/ARMS/blazor/" target="_blank" rel="noreferrer">The Blazor version of this dashboard</a></p>
      </footer>
    </div>
  `,
})
export class AppComponent {}
