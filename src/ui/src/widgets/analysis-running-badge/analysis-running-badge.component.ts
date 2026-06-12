import { Component, input } from '@angular/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIcon } from "@angular/material/icon";
import { ShortAnalysisDto } from '../../entities/resume-analysis';

@Component({
  selector: 'app-analysis-badge',
  standalone: true,
  imports: [MatProgressSpinnerModule, MatIcon],
  styles: [`
    :host { display: inline-flex; align-items: center; gap: 8px; }
    span { font-size: 12px; color: #666; }
    .completed { color: #72e99a }
    .failed, .canceled { color: #e75e5e }
  `],
  template: `
  @if (['Queued','Running'].includes(analysis()!.state)) {
    <mat-spinner diameter="24" />
    <span>Analysing from {{(analysis()!.dateTime)}} …</span>
  }
  @else {
    <mat-icon>{{analysis()!.state == 'Completed' ? 'check' : 'cross'}}</mat-icon>
    <span [class]="analysis()!.state.toLowerCase()">{{analysis()!.state}} at {{analysis()?.dateTime}}. {{analysis()!.failureReason}}</span>
  }
  `,
})
export class AnalysisRunningBadgeComponent {
  readonly analysis = input<ShortAnalysisDto>();
}
