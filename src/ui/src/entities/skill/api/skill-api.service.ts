import { inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { tap } from 'rxjs';
import { API_URL } from '../../../shared/api/api-url.token';
import { SkillDto } from '../model/skill.model';

@Injectable({ providedIn: 'root' })
export class SkillApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_URL);

  readonly skills = signal<SkillDto[]>([]);

  getAll() {
    return this.http
      .get<SkillDto[]>(`${this.apiUrl}/api/skills`)
      .pipe(tap(skills => this.skills.set(skills)));
  }

  // Ranking by occurrence count and limiting to maxCount happens server-side,
  // so only the relevant suggestions are ever sent over the wire.
  search(query: string, maxCount = 20) {
    let params = new HttpParams().set('maxCount', maxCount);
    if (query) params = params.set('query', query);

    return this.http.get<SkillDto[]>(`${this.apiUrl}/api/skills/search`, { params });
  }
}
