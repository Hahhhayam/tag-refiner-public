import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { TagApiService, TagDto } from '../../../entities/user';
import { Level, levels } from '../../../shared/utils/level.utils';

@Component({
  selector: 'app-change-level-dialog',
  standalone: true,
  imports: [ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatSelectModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>Change level — {{ data.skillName }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field>
          <mat-label>New level</mat-label>
          <mat-select formControlName="level">
            @for (l of allLevels; track l) {
              <mat-option [value]="l">{{ l }}</mat-option>
            }
          </mat-select>
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-button color="primary" (click)="save()" [disabled]="form.invalid || loading">Save</button>
    </mat-dialog-actions>
  `,
})
export class ChangeLevelDialogComponent {
  readonly data = inject<TagDto>(MAT_DIALOG_DATA);
  private readonly tagApi = inject(TagApiService);
  readonly dialogRef = inject(MatDialogRef<ChangeLevelDialogComponent>);

  protected readonly allLevels = levels();
  protected loading = false;

  protected readonly form = inject(FormBuilder).group({
    level: [this.data.level as Level, Validators.required],
  });

  protected save() {
    if (this.form.invalid) return;
    this.loading = true;
    this.tagApi.changeLevel(this.data.skillId, this.form.getRawValue().level as Level).subscribe({
      next: () => this.dialogRef.close(true),
      error: () => { this.loading = false; },
    });
  }
}
