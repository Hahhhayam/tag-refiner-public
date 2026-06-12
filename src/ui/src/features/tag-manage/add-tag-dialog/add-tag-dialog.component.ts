import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { TagApiService } from '../../../entities/user';
import { SkillApiService, SkillDto } from '../../../entities/skill';
import { Level, levels } from '../../../shared/utils/level.utils';

@Component({
  selector: 'app-add-tag-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule, MatFormFieldModule, MatInputModule,
    MatAutocompleteModule, MatSelectModule, MatButtonModule,
  ],
  template: `
    <h2 mat-dialog-title>Add tag</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="flex-col gap-8">
        <mat-form-field>
          <mat-label>Skill</mat-label>
          <input matInput formControlName="skillSearch"
                 [matAutocomplete]="auto"
                 (input)="filterSkills($event)" />
          <mat-autocomplete #auto (optionSelected)="selectSkill($event.option.value)">
            @for (skill of filteredSkills(); track skill.id) {
              <mat-option [value]="skill">{{ skill.canonicalName }}</mat-option>
            }
          </mat-autocomplete>
        </mat-form-field>

        <mat-form-field>
          <mat-label>Level</mat-label>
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
      <button mat-button color="primary" (click)="save()" [disabled]="!selectedSkill || form.controls.level.invalid || loading">
        Add
      </button>
    </mat-dialog-actions>
  `,
})
export class AddTagDialogComponent implements OnInit {
  private readonly tagApi = inject(TagApiService);
  private readonly skillApi = inject(SkillApiService);
  readonly dialogRef = inject(MatDialogRef<AddTagDialogComponent>);

  protected readonly allLevels = levels();
  protected readonly filteredSkills = signal<SkillDto[]>([]);
  protected selectedSkill: SkillDto | null = null;
  protected loading = false;

  protected readonly form = inject(FormBuilder).group({
    skillSearch: [''],
    level: ['Junior' as Level, Validators.required],
  });

  ngOnInit() {
    this.skillApi.getAll().subscribe(() => {
      this.filteredSkills.set(this.skillApi.skills());
    });
  }

  protected filterSkills(event: Event) {
    const q = (event.target as HTMLInputElement).value.toLowerCase();
    this.filteredSkills.set(
      this.skillApi.skills().filter(s => s.canonicalName.toLowerCase().includes(q)),
    );
    this.selectedSkill = null;
  }

  protected selectSkill(skill: SkillDto) {
    this.selectedSkill = skill;
    this.form.controls.skillSearch.setValue(skill.canonicalName);
  }

  protected save() {
    if (!this.selectedSkill || this.form.controls.level.invalid) return;
    this.loading = true;
    this.tagApi.addTag(this.selectedSkill.id, this.form.getRawValue().level as Level).subscribe({
      next: () => this.dialogRef.close(true),
      error: () => { this.loading = false; },
    });
  }
}
