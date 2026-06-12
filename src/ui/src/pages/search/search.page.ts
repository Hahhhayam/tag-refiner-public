import { Component, signal } from '@angular/core';
import { SearchFilters } from '../../entities/user';
import { SearchFormComponent } from '../../widgets/search-form/search-form.component';
import { SearchResultsComponent } from '../../features/candidate-search/search-results/search-results.component';

@Component({
  selector: 'app-search-page',
  standalone: true,
  imports: [SearchFormComponent, SearchResultsComponent],
  styles: [`.page { max-width: 900px; margin: 32px auto; padding: 0 16px; }`],
  template: `
    <div class="page">
      <h2>Find candidates</h2>
      <app-search-form (filtersChange)="filters.set($event)" />
      <div style="margin-top: 24px;">
        <app-search-results [filters]="filters()" />
      </div>
    </div>
  `,
})
export class SearchPageComponent {
  protected readonly filters = signal<SearchFilters>({ filters: [] });
}
