import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { UserApiService } from '../../../entities/user';
import { allKinds, ContactLinkKind } from '../../../shared/utils/contact-link.utils';

@Component({
  selector: 'app-add-contact-link',
  standalone: true,
  imports: [ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>Add contact link</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="flex-col gap-8">
        <mat-form-field>
          <mat-label>Kind</mat-label>
          <mat-select formControlName="kind">
            @for (k of kinds; track k) {
              <mat-option [value]="k">{{ k }}</mat-option>
            }
          </mat-select>
        </mat-form-field>
        <mat-form-field>
          <mat-label>Value</mat-label>
          <input matInput formControlName="value" />
          @if (form.controls.value.hasError('required')) {
            <mat-error>Required</mat-error>
          }
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-button color="primary" (click)="save()" [disabled]="form.invalid || loading">Add</button>
    </mat-dialog-actions>
  `,
})
export class AddContactLinkComponent {
  private readonly api = inject(UserApiService);
  readonly dialogRef = inject(MatDialogRef<AddContactLinkComponent>);

  protected readonly kinds = allKinds();
  protected loading = false;
  protected readonly form = inject(FormBuilder).group({
    kind: ['Email' as ContactLinkKind, Validators.required],
    value: ['', Validators.required],
  });

  protected save() {
    if (this.form.invalid) return;
    this.loading = true;
    const { kind, value } = this.form.getRawValue();
    this.api.addContactLink(kind as ContactLinkKind, value!).subscribe({
      next: () => this.dialogRef.close(true),
      error: () => { this.loading = false; },
    });
  }
}
