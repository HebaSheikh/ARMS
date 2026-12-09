import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Api, Retention } from '../api';

@Component({
  selector: 'app-retention',
  standalone: true,
  imports: [CommonModule],
  template: `
    <p class="eyebrow">Retention</p>
    <h1>A 730-day window and a 30-day grace period.</h1>
    <p class="lede">
      A candidate record is due for anonymising when it has been idle past the retention window, or when there is
      no GDPR consent on file and the grace period has run out. Anonymising keeps the row so the counts stay
      honest, and drops the personal data.
    </p>

    @if (data(); as d) {
      <p class="small muted">
        As of {{ d.asOf }} · retention window {{ d.retentionDays }} days · no-consent grace {{ d.noConsentGraceDays }} days
      </p>

      <div class="card" style="margin-top:12px">
        <table>
          <thead><tr><th>Candidate</th><th>Last activity</th><th>Why it is due</th></tr></thead>
          <tbody>
            @for (row of d.due; track row.id) {
              <tr>
                <td>{{ row.fullName }}</td>
                <td>{{ row.lastActivityOn }}</td>
                <td class="small muted">{{ row.reason }}</td>
              </tr>
            }
            @if (!d.due.length) {
              <tr><td colspan="3" class="muted">Nothing is due.</td></tr>
            }
          </tbody>
        </table>
      </div>
    } @else {
      <p class="muted">Loading…</p>
    }
  `,
})
export class RetentionPage implements OnInit {
  readonly data = signal<Retention | null>(null);

  constructor(public api: Api) {}

  async ngOnInit() {
    this.data.set(await this.api.retention());
  }
}
