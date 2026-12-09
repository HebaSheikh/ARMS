import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Api, Funnel } from '../api';

@Component({
  selector: 'app-funnel',
  standalone: true,
  imports: [CommonModule],
  template: `
    <p class="eyebrow">Funnel</p>
    <h1>How many candidates reached each stage.</h1>
    <p class="lede">
      The funnel counts every application that ever reached a stage, so a rejection later on does not erase the
      stage it got through. The weakest step is the one with the lowest conversion from the step before it.
    </p>

    @if (funnel(); as f) {
      <div class="card stack">
        @for (step of f.steps; track step.stage) {
          <div>
            <div class="row small" style="margin-bottom:6px">
              <strong>{{ step.stage }}</strong>
              <span class="muted">
                {{ step.reached }} reached@if (step.conversionFromPrevious !== null) { · {{ (step.conversionFromPrevious * 100) | number: '1.0-0' }}% of the step before }
              </span>
            </div>
            <div class="bar"><span [style.width.%]="width(step.reached)"></span></div>
          </div>
        }
      </div>

      @if (f.weakestStep; as weakest) {
        <p class="card" style="margin-top:16px">
          <span class="pill warn">Weakest step</span>
          <span style="margin-left:8px">{{ weakest.stage }} — {{ (weakest.conversionFromPrevious! * 100) | number: '1.0-0' }}% of the step before it.</span>
        </p>
      }
    } @else {
      <p class="muted">Loading the funnel…</p>
    }
  `,
})
export class FunnelPage implements OnInit {
  readonly funnel = signal<Funnel | null>(null);

  constructor(public api: Api) {}

  async ngOnInit() {
    this.funnel.set(await this.api.funnel());
  }

  width(reached: number) {
    const steps = this.funnel()?.steps ?? [];
    const top = Math.max(...steps.map((s) => s.reached), 1);
    return Math.round((reached / top) * 100);
  }
}
