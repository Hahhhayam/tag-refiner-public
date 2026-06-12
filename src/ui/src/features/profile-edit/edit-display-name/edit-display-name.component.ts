import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { UserApiService } from '../../../entities/user';

@Component({
  selector: 'app-edit-display-name',
  standalone: true,
  imports: [ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>Edit display name</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field class="full-width">
          <mat-label>Display name</mat-label>
          <input matInput formControlName="displayName" />
          @if (form.controls.displayName.hasError('required')) {
            <mat-error>Required</mat-error>
          }
          @if (form.controls.displayName.hasError('maxlength')) {
            <mat-error>Max 256 characters</mat-error>
          }
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-button color="primary" (click)="save()" [disabled]="form.invalid || loading">Save</button>
    </mat-dialog-actions>
  `,
})
export class EditDisplayNameComponent {
  private readonly api = inject(UserApiService);
  readonly dialogRef = inject(MatDialogRef<EditDisplayNameComponent>);
  private readonly current = inject<string>(MAT_DIALOG_DATA);

  protected loading = false;
  protected readonly form = inject(FormBuilder).group({
    displayName: [this.current, [Validators.required, Validators.maxLength(256)]],
  });

  protected save() {
    if (this.form.invalid) return;
    this.loading = true;
    this.api.updateDisplayName(this.form.getRawValue().displayName!).subscribe({
      next: () => this.dialogRef.close(true),
      error: () => { this.loading = false; },
    });
  }
}
