import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_URL } from '../../../shared/api/api-url.token';
import { ProfileDto, PublicProfileDto, CandidateSummaryDto } from '../model/user.model';
import { PagedResult } from '../../../shared/types/pagination';
import { ContactLinkKind } from '../../../shared/utils/contact-link.utils';
import { Level } from '../../../shared/utils/level.utils';

export interface SkillFilter {
  skillId: string;
  minLevel: Level;
}

export interface SearchFilters {
  filters: SkillFilter[];
}

@Injectable({ providedIn: 'root' })
export class UserApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_URL);

  getOwnProfile() {
    return this.http.get<ProfileDto>(`${this.apiUrl}/api/profile`);
  }

  getPublicProfile(userId: string) {
    return this.http.get<PublicProfileDto>(`${this.apiUrl}/api/candidates/${userId}`);
  }

  updateDisplayName(displayName: string) {
    return this.http.put(`${this.apiUrl}/api/profile/display-name`, { displayName });
  }

  updateAvatar(avatarUrl: string | null) {
    return this.http.put(`${this.apiUrl}/api/profile/avatar`, { avatarUrl });
  }

  addContactLink(kind: ContactLinkKind, value: string) {
    return this.http.post(`${this.apiUrl}/api/profile/contact-links`, { kind, value });
  }

  removeContactLink(kind: ContactLinkKind, value: string) {
    return this.http.delete(`${this.apiUrl}/api/profile/contact-links`, { body: { kind, value } });
  }

  uploadResume(text: string) {
    return this.http.post<string>(`${this.apiUrl}/api/profile/resume`, { resumeText: text });
  }

  searchCandidates(filters: SearchFilters, page = 1, pageSize = 20) {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    filters.filters.forEach((f, i) => {
      params = params
        .set(`filters[${i}].skillId`, f.skillId)
        .set(`filters[${i}].minLevel`, f.minLevel);
    });
    return this.http.get<PagedResult<CandidateSummaryDto>>(`${this.apiUrl}/api/candidates`, { params });
  }

  deleteAccount() {
    return this.http.delete(`${this.apiUrl}/api/profile`);
  }
}
