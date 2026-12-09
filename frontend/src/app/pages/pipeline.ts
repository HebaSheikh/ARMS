import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Api, Application, Candidate, Job, STAGES } from '../api';

@Component({
  selector: 'app-pipeline',
  standalone: true,
  imports: [CommonModule],
  template: `
    <p class="eyebrow">Pipeline</p>
    <h1>Every stage change goes through one rules table.</h1>
    <p class="lede">
      Each application sits at one stage. The allowed next stages come from the API's pipeline rules, so an
      illegal jump is refused by the server rather than hidden by the screen.
    </p>

    <div class="row" style="margin-bottom:14px">
      <label class="small muted">Job
        <select (change)="filter($any($event.target).value)">
          <option value="">All jobs</option>
          @for (job of jobs(); track job.id) {
            <option [value]="job.id">{{ job.id }} — {{ job.title }}</option>
          }
        </select>
      </label>
      <span class="small muted">{{ rows().length }} applications</span>
    </div>

    @if (error()) { <p class="pill warn">{{ error() }}</p> }

    <div class="card">
      <table>
        <thead><tr><th>Application</th><th>Candidate</th><th>Job</th><th>Stage</th><th>Move to</th></tr></thead>
        <tbody>
          @for (row of rows(); track row.application.id) {
            <tr>
              <td>{{ row.application.id }}</td>
              <td>{{ row.candidate }}</td>
              <td>{{ row.job }}</td>
              <td><span class="pill" [class.good]="row.application.stage === 4">{{ stageName(row.application.stage) }}</span></td>
              <td>
                @if (api.nextSteps(row.application.stage).length) {
                  <select (change)="move(row.application.id, $any($event.target).value, $any($event.target))">
                    <option value="">Choose…</option>
                    @for (step of api.nextSteps(row.application.stage); track step) {
                      <option [value]="step">{{ stageName(step) }}</option>
                    }
                  </select>
                } @else {
                  <span class="small muted">final stage</span>
                }
              </td>
            </tr>
          }
        </tbody>
      </table>
    </div>
  `,
})
export class PipelinePage implements OnInit {
  readonly rows = signal<{ application: Application; candidate: string; job: string }[]>([]);
  readonly jobs = signal<Job[]>([]);
  readonly error = signal<string | null>(null);
  private all: { application: Application; candidate: string; job: string }[] = [];

  constructor(public api: Api) {}

  async ngOnInit() {
    const [applications, candidates, jobs] = await Promise.all([
      this.api.applicationsFor(),
      this.api.candidates(),
      this.api.jobs(),
    ]);
    const byCandidate = new Map<string, Candidate>(candidates.map((c) => [c.id, c]));
    const byJob = new Map<string, Job>(jobs.map((j) => [j.id, j]));
    this.jobs.set(jobs);
    this.all = applications.map((application) => ({
      application,
      candidate: byCandidate.get(application.candidateId)?.fullName ?? application.candidateId,
      job: byJob.get(application.jobId)?.title ?? application.jobId,
    }));
    this.rows.set(this.all);
  }

  stageName(stage: number) { return STAGES[stage] ?? String(stage); }

  filter(jobId: string) {
    this.rows.set(jobId ? this.all.filter((r) => r.application.jobId === jobId) : this.all);
  }

  async move(id: string, value: string, element: HTMLSelectElement) {
    if (!value) return;
    this.error.set(null);
    try {
      await this.api.move(id, Number(value));
      this.rows.set([...this.rows()]);
    } catch (problem) {
      this.error.set((problem as Error).message);
      element.value = '';
    }
  }
}
