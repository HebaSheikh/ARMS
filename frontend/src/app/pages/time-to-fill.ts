import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Api, TimeToFill } from '../api';

@Component({
  selector: 'app-time-to-fill',
  standalone: true,
  imports: [CommonModule],
  template: `
    <p class="eyebrow">Time to fill</p>
    <h1>Days from opening a job to the first hire.</h1>
    <p class="lede">
      Only jobs that were actually filled count. A job that is still open has no time to fill yet, and the API
      leaves it out rather than counting it as zero.
    </p>

    @if (data(); as d) {
      <div class="grid" style="margin-bottom:18px">
        <div class="card">
          <p class="kpi-label">Average</p>
          <p class="kpi-value">{{ d.averageDays }} days</p>
        </div>
        <div class="card">
          <p class="kpi-label">Median</p>
          <p class="kpi-value">{{ d.medianDays }} days</p>
        </div>
        <div class="card">
          <p class="kpi-label">Hires, last 90 days</p>
          <p class="kpi-value">{{ d.hiresLast90Days }}</p>
        </div>
      </div>

      <div class="card">
        <table>
          <thead><tr><th>Job</th><th>Department</th><th>Days to fill</th></tr></thead>
          <tbody>
            @for (row of d.perJob; track row.jobId) {
              <tr><td>{{ row.title }}</td><td>{{ row.department }}</td><td>{{ row.days }}</td></tr>
            }
          </tbody>
        </table>
      </div>
    } @else {
      <p class="muted">Loading…</p>
    }
  `,
})
export class TimeToFillPage implements OnInit {
  readonly data = signal<TimeToFill | null>(null);

  constructor(public api: Api) {}

  async ngOnInit() {
    this.data.set(await this.api.timeToFill());
  }
}
