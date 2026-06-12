import { Component, inject, input, OnChanges } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { UserApiService, SearchFilters, CandidateSummaryDto } from '../../../entities/user';
import { TagChipComponent } from '../../../entities/user/ui/tag-chip.component';

@Component({
  selector: 'app-search-results',
  standalone: true,
  imports: [RouterLink, MatCardModule, MatPaginatorModule, TagChipComponent],
  styles: [`
    .tags-row { display: flex; flex-wrap: wrap; gap: 8px; align-items: center; }
  `],
  template: `
    <div class="results">
      @for (profile of profiles; track profile.userId) {
        <mat-card [routerLink]="['/profiles', profile.userId]" style="cursor:pointer; margin-bottom: 12px;">
          <mat-card-header>
            <mat-card-title>{{ profile.displayName }}</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="tags-row">
              @for (tag of profile.tags; track tag.skillId) {
                <app-tag-chip [tag]="tag" />
              }
            </div>
          </mat-card-content>
        </mat-card>
      }
      @if (profiles.length === 0 && !loading) {
        <p>No candidates match your filters.</p>
      }
    </div>

    <mat-paginator
      [length]="totalCount"
      [pageSize]="pageSize"
      (page)="onPage($event)" />
  `,
})
export class SearchResultsComponent implements OnChanges {
  readonly filters = input<SearchFilters>({ filters: [] });

  private readonly api = inject(UserApiService);

  protected profiles: CandidateSummaryDto[] = [];
  protected totalCount = 0;
  protected pageSize = 20;
  protected page = 1;
  protected loading = false;

  ngOnChanges() {
    this.page = 1;
    this.fetch();
  }

  protected onPage(event: PageEvent) {
    this.page = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.fetch();
  }

  // The BE already returns at most 5 tags per candidate, with filter-matching
  // skills sorted to the front (see SearchCandidatesHandler.SelectVisibleTags) —
  // so profile.tags can be rendered inline as-is, with no client-side sorting/slicing.
  private fetch() {
    this.loading = true;
    this.api.searchCandidates(this.filters(), this.page, this.pageSize).subscribe({
      next: result => {
        this.profiles = result.items;
        this.totalCount = result.totalCount;
        this.loading = false;
      },
      error: () => { this.loading = false; },
    });
  }
}
