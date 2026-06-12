import { Component, DestroyRef, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AnalysisApiService, AnalysisHubService, ShortAnalysisDto } from '../../entities/resume-analysis';
import { TagDto } from '../../entities/user';
import { AnalysisRunningBadgeComponent } from '../analysis-running-badge/analysis-running-badge.component';
import { TagListReadonlyComponent } from '../tag-list-readonly/tag-list-readonly.component';

@Component({
  selector: 'app-analysis-status',
  standalone: true,
  imports: [AnalysisRunningBadgeComponent, TagListReadonlyComponent],
  styles: [`.state { margin-bottom: 12px; }`],
  template: `
    <div class="state">
      <app-analysis-badge [analysis]="analysis()" />
    </div>
    <app-tag-list-readonly [tags]="liveTags()" />
  `,
})
export class AnalysisStatusComponent {
  readonly analysis = input.required<ShortAnalysisDto>();
  readonly changed = output<void>();

  private readonly analysisApi = inject(AnalysisApiService);
  private readonly hub = inject(AnalysisHubService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly liveTags = signal<TagDto[]>([]);

  private trackedAnalysisId: string | null = null;

  constructor() {
    effect(() => {
      const id = this.analysis().id;
      if (id !== this.trackedAnalysisId) {
        this.trackedAnalysisId = id;
        this.trackLiveTags(id);
      }
    });
  }

  private trackLiveTags(analysisId: string) {
    this.analysisApi.getStatus(analysisId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(status => this.liveTags.set(status.appliedTags));

    const { state, suggestions } = this.hub.joinAnalysis(analysisId);

    state
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(dto => {
        if (dto.state !== 'Queued' && dto.state !== 'Running') this.changed.emit();
      });

    suggestions
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(({ tag }) => this.addLiveTag(tag));
  }

  private addLiveTag(tag: TagDto) {
    this.liveTags.update(current =>
      current.some(t => t.skillId === tag.skillId) ? current : [...current, tag]
    );
  }
}
