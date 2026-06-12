import { Component, inject, OnInit, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Subject } from 'rxjs';
import { debounceTime, switchMap } from 'rxjs/operators';
import { SearchFilters, SkillFilter } from '../../entities/user';
import { SkillApiService, SkillDto } from '../../entities/skill';
import { Level, levels } from '../../shared/utils/level.utils';

@Component({
  selector: 'app-search-form',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule, MatInputModule,
    MatAutocompleteModule, MatSelectModule,
    MatChipsModule, MatButtonModule, MatIconModule,
  ],
  styles: [`
    .picker { display: flex; gap: 16px; flex-wrap: wrap; align-items: baseline; }
  `],
  template: `
    <div>
      <form [formGroup]="form" class="picker">
        <mat-form-field>
          <mat-label>Skill</mat-label>
          <input matInput formControlName="skillSearch"
                 [matAutocomplete]="auto"
                 (input)="filterSkills($event)" />
          <mat-autocomplete #auto (optionSelected)="selectSkill($event.option.value)">
            @for (s of filteredSkills(); track s.id) {
              <mat-option [value]="s">{{ s.canonicalName }}</mat-option>
            }
          </mat-autocomplete>
        </mat-form-field>

        <mat-form-field>
          <mat-label>Min level</mat-label>
          <mat-select formControlName="minLevel">
            <mat-option [value]="null">Any</mat-option>
            @for (l of allLevels; track l) {
              <mat-option [value]="l">{{ l }}</mat-option>
            }
          </mat-select>
        </mat-form-field>

        <button mat-stroked-button type="button" [disabled]="!canAddFilter()" (click)="addFilter()">
          <mat-icon>add</mat-icon> Add filter
        </button>
      </form>

      @if (filters().length > 0) {
        <mat-chip-set aria-label="Active skill filters">
          @for (f of filters(); track f.skillId) {
            <mat-chip (removed)="removeFilter(f)">
              {{ skillName(f.skillId) }} ≥ {{ f.minLevel }}
              <button matChipRemove aria-label="Remove filter"><mat-icon>cancel</mat-icon></button>
            </mat-chip>
          }
        </mat-chip-set>
      }
    </div>
  `,
})
export class SearchFormComponent implements OnInit {
  private static readonly MaxSuggestions = 20;
  private static readonly SearchDebounceMs = 250;

  readonly filtersChange = output<SearchFilters>();

  private readonly skillApi = inject(SkillApiService);
  protected readonly filteredSkills = signal<SkillDto[]>([]);
  protected readonly allLevels = levels();
  protected readonly filters = signal<SkillFilter[]>([]);

  private selectedSkill: SkillDto | null = null;

  // Looked-up names for chips: populated as skills are picked, since the
  // suggestion list is now a small server-ranked window, not the full catalogue.
  private readonly skillNames = new Map<string, string>();

  // Ranking by occurrence count and capping result size now happens server-side
  // (see SkillApiService.search) — debounced here so we don't hit the BE on every keystroke.
  private readonly searchQuery$ = new Subject<string>();

  protected readonly form = inject(FormBuilder).group({
    skillSearch: [''],
    minLevel: [null as Level | null],
  });

  ngOnInit() {
    this.searchQuery$.pipe(
      debounceTime(SearchFormComponent.SearchDebounceMs),
      switchMap(query => this.skillApi.search(query, SearchFormComponent.MaxSuggestions)),
    ).subscribe(skills => this.filteredSkills.set(skills));

    this.searchQuery$.next('');
  }

  protected filterSkills(event: Event) {
    const query = (event.target as HTMLInputElement).value;
    this.selectedSkill = null;
    this.searchQuery$.next(query);
  }

  protected selectSkill(skill: SkillDto) {
    this.selectedSkill = skill;
    this.skillNames.set(skill.id, skill.canonicalName);
    this.form.controls.skillSearch.setValue(skill.canonicalName, { emitEvent: false });
  }

  // A filter can be added once a skill is picked from the dropdown (so its id is
  // known) and isn't already in the active list — a skill can only be filtered once.
  protected canAddFilter(): boolean {
    return this.selectedSkill !== null
      && !this.filters().some(f => f.skillId === this.selectedSkill!.id);
  }

  protected addFilter() {
    if (!this.canAddFilter()) return;

    const skill = this.selectedSkill!;
    const minLevel = this.form.getRawValue().minLevel ?? this.allLevels[0]; // "Any" = lowest level

    this.filters.update(current => [...current, { skillId: skill.id, minLevel }]);
    this.resetPicker();
    this.emitFilters();
  }

  protected removeFilter(filter: SkillFilter) {
    this.filters.update(current => current.filter(f => f.skillId !== filter.skillId));
    this.emitFilters();
  }

  protected skillName(skillId: string): string {
    return this.skillNames.get(skillId) ?? skillId;
  }

  private resetPicker() {
    this.selectedSkill = null;
    this.form.reset({ skillSearch: '', minLevel: null });
    this.searchQuery$.next('');
  }

  private emitFilters() {
    this.filtersChange.emit({ filters: this.filters() });
  }
}
