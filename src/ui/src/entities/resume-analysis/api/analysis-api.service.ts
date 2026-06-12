import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_URL } from '../../../shared/api/api-url.token';
import { AnalysisStatusDto } from '../model/analysis.model';

@Injectable({ providedIn: 'root' })
export class AnalysisApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_URL);

  getStatus(id: string) {
    return this.http.get<AnalysisStatusDto>(`${this.apiUrl}/api/profile/resume/analyses/${id}`);
  }

  cancel(id: string) {
    return this.http.post(`${this.apiUrl}/api/profile/resume/analyses/${id}/cancel`, {});
  }
}
