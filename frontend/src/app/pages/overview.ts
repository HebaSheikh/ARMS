import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Api, Agency, Dashboard } from '../api';

@Component({
  selector: 'app-overview',
  standalone: true,
  imports: [CommonModule],
  template: `
    <p class="eyebrow">.NET 8 · C# · Angular</p>
    <h1>A hiring pipeline that enforces its own rules.</h1>
    <p class="lede">
      ARMS tracks candidates from application to placement for an invented agency. The stage rules, the funnel
      maths, time-to-fill and the GDPR retention window are ordinary C# in the ARMS API; this page is the Angular
      client that reads it.
    </p>

    @if (agency(); as a) {
      <p class="small muted">Snapshot date {{ a.snapshotDate }} — fixed so the numbers never drift.</p>
    }

    @if (dashboard(); as d) {
      <h2>Today at {{ agency()?.name }}</h2>
      <div class="grid">
        <div class="card">
          <p class="kpi-label">Open jobs</p>
          <p class="kpi-value">{{ d.snapshot.openJobs }}</p>
          <p class="kpi-note">{{ d.snapshot.openPositions }} positions</p>
        </div>
        <div class="card">
          <p class="kpi-label">Active applications</p>
          <p class="kpi-value">{{ d.snapshot.activeApplications }}</p>
          <p class="kpi-note">still in the pipeline</p>
        </div>
        <div class="card">
          <p class="kpi-label">Hires, last 90 days</p>
          <p class="kpi-value">{{ d.snapshot.hiresLast90Days }}</p>
          <p class="kpi-note">{{ d.fees.placements }} placements on record</p>
        </div>
        <div class="card">
          <p class="kpi-label">Average time to fill</p>
          <p class="kpi-value">{{ d.snapshot.averageTimeToFillDays }} days</p>
          <p class="kpi-note">first hire, job open date to hire date</p>
        </div>
        <div class="card">
          <p class="kpi-label">Placement fees</p>
          <p class="kpi-value">{{ d.fees.total | number: '1.0-0' }} EGP</p>
          <p class="kpi-note">at the agency's bands</p>
        </div>
        <div class="card">
          <p class="kpi-label">Candidates to anonymise</p>
          <p class="kpi-value">{{ d.snapshot.candidatesDueForAnonymisation }}</p>
          <p class="kpi-note">past the retention window or without consent</p>
        </div>
      </div>

      <h2 style="margin-top:26px">Applications by stage</h2>
      <div class="card">
        <table>
          <thead><tr><th>Stage</th><th>Applications</th></tr></thead>
          <tbody>
            @for (entry of stageRows(); track entry.stage) {
              <tr><td>{{ entry.stage }}</td><td>{{ entry.count }}</td></tr>
            }
          </tbody>
        </table>
      </div>
    } @else {
      <p class="muted">Loading the numbers…</p>
    }

    @if (!api.live) {
      <p class="small muted" style="margin-top:18px">
        This page is the real Angular client reading the responses the ARMS API returned for the sample agency.
        Open it with <code>?api=http://localhost:5099</code> to drive a running API instead.
      </p>
    }
  `,
})
export class OverviewPage implements OnInit {
  readonly agency = signal<Agency | null>(null);
  readonly dashboard = signal<Dashboard | null>(null);
  readonly stageRows = signal<{ stage: string; count: number }[]>([]);

  constructor(public api: Api) {}

  async ngOnInit() {
    const [agency, dashboard] = await Promise.all([this.api.agency(), this.api.dashboard()]);
    this.agency.set(agency);
    this.dashboard.set(dashboard);
    this.stageRows.set(Object.entries(dashboard.stageCounts).map(([stage, count]) => ({ stage, count })));
  }
}
