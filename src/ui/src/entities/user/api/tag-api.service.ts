import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_URL } from '../../../shared/api/api-url.token';
import { Level } from '../../../shared/utils/level.utils';

@Injectable({ providedIn: 'root' })
export class TagApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_URL);

  addTag(skillId: string, level: Level) {
    return this.http.post(`${this.apiUrl}/api/profile/tags`, { skillId, level });
  }

  changeLevel(skillId: string, newLevel: Level) {
    return this.http.put(`${this.apiUrl}/api/profile/tags/${skillId}`, { newLevel });
  }

  removeTag(skillId: string) {
    return this.http.delete(`${this.apiUrl}/api/profile/tags/${skillId}`);
  }
}
