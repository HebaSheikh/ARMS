import { Injectable } from '@angular/core';

/** Shapes returned by the ARMS API (src/ARMS.Api). */
export interface Agency { name: string; description: string; snapshotDate: string; dataIsFictional: boolean; }
export interface Job { id: string; title: string; department: string; location: string; openings: number; openedOn: string; closedOn: string | null; isOpen: boolean; }
export interface Candidate { id: string; fullName: string; email: string | null; source: string; addedOn: string; lastActivityOn: string; gdprConsent: boolean; anonymisedOn: string | null; }
export interface Application { id: string; candidateId: string; jobId: string; stage: number; appliedOn: string; stageChangedOn: string; rejectionReason: string | null; furthestStage: number | null; }
export interface FunnelStep { stage: string; reached: number; conversionFromPrevious: number | null; }
export interface Funnel { jobId: string | null; steps: FunnelStep[]; weakestStep: FunnelStep | null; }
export interface TimeToFillRow { jobId: string; title: string; department: string; days: number; }
export interface TimeToFill { perJob: TimeToFillRow[]; averageDays: number; medianDays: number; hiresLast90Days: number; }
export interface RetentionDue { id: string; fullName: string; lastActivityOn: string; reason: string; }
export interface Retention { asOf: string; retentionDays: number; noConsentGraceDays: number; due: RetentionDue[]; }
export interface Dashboard {
  snapshot: { openJobs: number; openPositions: number; activeApplications: number; hiresLast90Days: number; averageTimeToFillDays: number; candidatesDueForAnonymisation: number };
  stageCounts: Record<string, number>;
  fees: { placements: number; total: number; detail: { id: string; jobId: string; fee: { annualSalary: number; percent: number; amount: number } }[] };
}

export const STAGES = ['Applied', 'Screening', 'Interview', 'Offer', 'Hired', 'Rejected', 'Withdrawn'];

/**
 * Reads the ARMS API. When the page is opened with ?api=http://localhost:5099 (or
 * window.ARMS_API_BASE is set before boot) every call goes to the running ASP.NET Core API.
 * Otherwise it reads the responses recorded from that same API at build time, which is what
 * the GitHub Pages demo serves, since Pages can only host static files.
 */
@Injectable({ providedIn: 'root' })
export class Api {
  private readonly base = Api.resolveBase();
  readonly live = this.base !== null;
  private applications: Application[] | null = null;

  private static resolveBase(): string | null {
    const fromQuery = new URLSearchParams(location.search).get('api');
    const fromWindow = (window as unknown as { ARMS_API_BASE?: string }).ARMS_API_BASE;
    const base = fromQuery ?? fromWindow ?? null;
    return base ? base.replace(/\/$/, '') : null;
  }

  private async load<T>(name: string, livePath = name): Promise<T> {
    const url = this.live ? `${this.base}/api/${livePath}` : `assets/api/${name}.json`;
    const response = await fetch(url);
    if (!response.ok) throw new Error(`${url} answered ${response.status}`);
    return (await response.json()) as T;
  }

  agency() { return this.load<Agency>('agency'); }
  jobs() { return this.load<Job[]>('jobs'); }
  candidates() { return this.load<Candidate[]>('candidates'); }
  funnel() { return this.load<Funnel>('funnel'); }
  timeToFill() { return this.load<TimeToFill>('time-to-fill'); }
  retention() { return this.load<Retention>('retention-due', 'retention/due'); }
  dashboard() { return this.load<Dashboard>('dashboard'); }

  async applicationsFor(): Promise<Application[]> {
    if (!this.applications) this.applications = await this.load<Application[]>('applications');
    return this.applications;
  }

  /** The same move rule the API enforces, kept in step with PipelineRules.NextSteps in C#. */
  nextSteps(stage: number): number[] {
    switch (stage) {
      case 0: return [1, 5, 6];
      case 1: return [2, 5, 6];
      case 2: return [3, 5, 6];
      case 3: return [4, 5, 6];
      default: return [];
    }
  }

  async move(id: string, stage: number): Promise<void> {
    if (this.live) {
      const response = await fetch(`${this.base}/api/applications/${id}/move`, {
        method: 'POST',
        headers: { 'content-type': 'application/json' },
        body: JSON.stringify({ stage }),
      });
      if (!response.ok) {
        const problem = await response.json().catch(() => ({ error: `HTTP ${response.status}` }));
        throw new Error(problem.error ?? `HTTP ${response.status}`);
      }
      this.applications = null;
      return;
    }
    const list = await this.applicationsFor();
    const found = list.find((a) => a.id === id);
    if (!found) return;
    if (!this.nextSteps(found.stage).includes(stage)) throw new Error(`${STAGES[stage]} is not a legal next stage`);
    found.stage = stage;
    found.stageChangedOn = new Date().toISOString().slice(0, 10);
  }
}
