import { Routes } from '@angular/router';
import { OverviewPage } from './pages/overview';
import { PipelinePage } from './pages/pipeline';
import { FunnelPage } from './pages/funnel';
import { TimeToFillPage } from './pages/time-to-fill';
import { RetentionPage } from './pages/retention';

export const routes: Routes = [
  { path: '', component: OverviewPage },
  { path: 'pipeline', component: PipelinePage },
  { path: 'funnel', component: FunnelPage },
  { path: 'time-to-fill', component: TimeToFillPage },
  { path: 'retention', component: RetentionPage },
  { path: '**', redirectTo: '' },
];
