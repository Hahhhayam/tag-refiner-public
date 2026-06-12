import { Component, computed, DestroyRef, effect, inject, input, output, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { AnalysisApiService, AnalysisHubService, AnalysisStateChangedDto, ShortAnalysisDto } from '../../../entities/resume-analysis';
import { UserApiService } from '../../../entities/user';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { AnalysisRunningBadgeComponent } from '../../../widgets/analysis-running-badge/analysis-running-badge.component';

const MAX_BYTES = 500 * 1024;

function requiredResumeText(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  return typeof value === 'string' && value.trim().length > 0 ? null : { required: true };
}

function maxResumeSize(control: AbstractControl): ValidationErrors | null {
  const len = new Blob([control.value ?? '']).size;
  return len > MAX_BYTES ? { tooLarge: { actual: len, max: MAX_BYTES } } : null;
}

@Component({
  selector: 'app-resume-upload-form',
  standalone: true,
  imports: [
    ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatButtonModule,
    AnalysisRunningBadgeComponent,
  ],
  styles: [`.actions { display: flex; align-items: center; gap: 16px; margin-top: 4px; }`],
  template: `
    <form [formGroup]="form" (ngSubmit)="submit()">
      <mat-form-field class="full-width">
        <mat-label>Resume (plain text)</mat-label>
        <textarea matInput formControlName="text" rows="12"></textarea>
        @if (form.controls.text.hasError('required')) {
          <mat-error>Resume text is required</mat-error>
        }
        @if (form.controls.text.hasError('tooLarge')) {
          <mat-error>Resume exceeds 500 KB</mat-error>
        }
      </mat-form-field>
      <div class="actions">
        <button mat-raised-button color="primary" type="submit" [disabled]="form.invalid || loading() || (unchanged() && !analysisIncomplete())">
          Upload &amp; analyse
        </button>
        @if (analysisState(); as state) {
          <app-analysis-badge [analysis]="state" />
        }
      </div>
    </form>
  `,
})
export class ResumeUploadFormComponent {
  readonly resumeText = input<string | null>(null);
  readonly analysis = input<ShortAnalysisDto | null>(null);
  readonly completed = output<void>();
  readonly uploaded = output<string>();

  private readonly api = inject(UserApiService);
  private readonly analysisApi = inject(AnalysisApiService);
  private readonly hub = inject(AnalysisHubService);
  private readonly dialog = inject(MatDialog);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly loading = signal(false);
  protected readonly analysisState = signal<ShortAnalysisDto | null>(null);

  protected readonly form = inject(FormBuilder).group({
    text: ['', [requiredResumeText, maxResumeSize]],
  });

  private readonly currentText = toSignal(this.form.controls.text.valueChanges, {
    initialValue: this.form.controls.text.value,
  });

  protected readonly unchanged = computed(() => (this.currentText() ?? '') === (this.resumeText() ?? ''));

  protected readonly analysisIncomplete = computed(() => {
    const state = this.analysisState()?.state;
    return state !== undefined && state !== 'Completed';
  });

  constructor() {
    effect(() => {
      const text = this.resumeText();
      if (text && this.form.pristine) {
        this.form.patchValue({ text });
      }
    });

    effect(() => {
      const analysis = this.analysis();
      if (!analysis) {
        this.analysisState.set(null);
        return;
      }

      this.analysisState.set(analysis);

      if (analysis.state === 'Queued' || analysis.state === 'Running') {
        this.subscribeToAnalysisUpdates(analysis.id);
      }
    });
  }

  protected submit() {
    if (this.form.invalid) return;

    const state = this.analysisState();
    if (state?.state === 'Queued' || state?.state === 'Running') {
      this.dialog.open(ConfirmDialogComponent, {
        data: {
          title: 'Cancel current analysis?',
          message: 'Are you sure you want to cancel the current analysis and start over?',
          confirmLabel: 'Yes, start over',
        },
      }).afterClosed().subscribe(confirmed => {
        if (!confirmed) return;
        this.analysisApi.cancel(state.id).subscribe({
          next: () => this.doUpload(),
          error: () => this.doUpload(),
        });
      });
    } else {
      this.doUpload();
    }
  }

  private doUpload() {
    this.loading.set(true);
    this.api.uploadResume(this.form.getRawValue().text!).subscribe({
      next: (analysisId) => {
        this.loading.set(false);
        this.form.markAsPristine();
        this.analysisState.set({ id: analysisId, state: 'Queued', dateTime: null, failureReason: null });
        this.subscribeToAnalysisUpdates(analysisId);
        this.uploaded.emit(analysisId);
      },
      error: () => { this.loading.set(false); },
    });
  }

  private subscribeToAnalysisUpdates(analysisId: string) {
    this.hub.joinAnalysis(analysisId).state
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(state => {
        this.analysisState.set(toShortAnalysis(state));
        if (state.state === 'Completed' || state.state === 'Failed' || state.state === 'Cancelled') {
          this.completed.emit();
        }
      });
  }
}

function toShortAnalysis(dto: AnalysisStateChangedDto): ShortAnalysisDto {
  return {
    id: dto.analysisId,
    state: dto.state,
    dateTime: dto.completedAt ?? dto.startedAt,
    failureReason: dto.failureReason,
  };
}

