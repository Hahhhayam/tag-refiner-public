import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { MatDividerModule } from '@angular/material/divider';
import { UserApiService, ProfileDto } from '../../entities/user';
import { ProfileCardComponent } from '../../widgets/profile-card/profile-card.component';
import { AnalysisStatusComponent } from '../../widgets/analysis-status/analysis-status.component';
import { TagListComponent } from '../../widgets/tag-list/tag-list.component';
import { ResumeUploadFormComponent } from '../../features/resume-upload/resume-upload-form/resume-upload-form.component';
import { DeleteAccountButtonComponent } from '../../features/account-delete/delete-account-button/delete-account-button.component';

@Component({
  selector: 'app-own-profile-page',
  standalone: true,
  imports: [
    MatDividerModule,
    ProfileCardComponent, 
    AnalysisStatusComponent, 
    TagListComponent,
    ResumeUploadFormComponent,
    DeleteAccountButtonComponent,
  ],
  styles: [`
    .page { max-width: 800px; margin: 32px auto; padding: 0 16px; }
    section { margin-bottom: 32px; }
  `],
  template: `
    @if (profile()) {
      <div class="page">
        <section>
          <app-profile-card
            [profile]="profile()!"
            [editable]="true"
            (changed)="reload()" />
        </section>

        <mat-divider />

        <section>
          <h3>Resume</h3>
          <app-resume-upload-form
            [resumeText]="profile()!.resumeText"
            [analysis]="profile()!.analysis"
            (uploaded)="reload()"
            (completed)="reload()" />
        </section>

        <mat-divider />

        <section>
          @if (isAnalyzing()) {
            <app-analysis-status
              [analysis]="profile()!.analysis!"
              (changed)="reload()" />
          } @else {
            <app-tag-list
              [tags]="profile()!.tags"
              (changed)="reload()" />
          }
        </section>

        <mat-divider />

        <section style="margin-top: 48px;">
          <app-delete-account-button />
        </section>
      </div>
    }
  `,
})
export class OwnProfilePageComponent implements OnInit {
  private readonly api = inject(UserApiService);

  protected readonly profile = signal<ProfileDto | null>(null);

  protected readonly isAnalyzing = computed(() => {
    const state = this.profile()?.analysis?.state;
    return state === 'Queued' || state === 'Running';
  });

  ngOnInit() { this.reload(); }

  protected reload() {
    this.api.getOwnProfile().subscribe(p => {
      this.profile.set(p);
    });
  }
}
