import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { UserApiService } from '../../../entities/user';

@Component({
  selector: 'app-edit-avatar',
  standalone: true,
  imports: [ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>Edit avatar</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>Avatar URL (HTTPS)</mat-label>
          <input matInput formControlName="avatarUrl" placeholder="Leave empty to remove" />
          @if (form.controls.avatarUrl.hasError('pattern')) {
            <mat-error>Must be an HTTPS URL</mat-error>
          }
        </mat-form-field>
        @if (form.controls.avatarUrl.value) {
          <img [src]="form.controls.avatarUrl.value" alt="preview" style="max-width:100px; margin-top:8px;" />
        }
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-button color="primary" (click)="save()" [disabled]="form.invalid || loading">Save</button>
    </mat-dialog-actions>
  `,
})
export class EditAvatarComponent {
  private readonly api = inject(UserApiService);
  readonly dialogRef = inject(MatDialogRef<EditAvatarComponent>);
  private readonly current = inject<string | null>(MAT_DIALOG_DATA);

  protected loading = false;
  protected readonly form = inject(FormBuilder).group({
    avatarUrl: [this.current, Validators.pattern(/^https:\/\/.+/)],
  });

  protected save() {
    if (this.form.invalid) return;
    this.loading = true;
    const url = this.form.getRawValue().avatarUrl || null;
    this.api.updateAvatar(url).subscribe({
      next: () => this.dialogRef.close(true),
      error: () => { this.loading = false; },
    });
  }
}
