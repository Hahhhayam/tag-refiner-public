import { computed, inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { API_URL } from '../api/api-url.token';

interface TokenPair {
  accessToken: string;
  refreshToken: string;
}

interface RefreshResponse {
  accessToken: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_URL);

  readonly accessToken = signal<string | null>(localStorage.getItem('accessToken'));
  private readonly refreshTokenValue = signal<string | null>(localStorage.getItem('refreshToken'));

  readonly isLoggedIn = computed(() => this.accessToken() !== null);

  /** Whether a refresh token is present — i.e. whether a silent refresh could possibly succeed. */
  readonly hasRefreshToken = computed(() => this.refreshTokenValue() !== null);

  login(email: string, password: string) {
    return this.http
      .post<TokenPair>(`${this.apiUrl}/api/auth/login`, { email, password })
      .pipe(tap(tokens => this.storeTokens(tokens)));
  }

  register(email: string, displayName: string, password: string) {
    return this.http
      .post<TokenPair>(`${this.apiUrl}/api/auth/register`, { email, displayName, password })
      .pipe(tap(tokens => this.storeTokens(tokens)));
  }

  refresh() {
    return this.http
      .post<RefreshResponse>(`${this.apiUrl}/api/auth/refresh`, {
        refreshToken: this.refreshTokenValue(),
      })
      .pipe(
        tap(res => {
          this.accessToken.set(res.accessToken);
          localStorage.setItem('accessToken', res.accessToken);
        }),
      );
  }

  logout() {
    return this.http
      .post(`${this.apiUrl}/api/auth/logout`, {
        refreshToken: this.refreshTokenValue(),
      })
      .pipe(tap(() => this.clearTokens()));
  }

  clearTokens() {
    this.accessToken.set(null);
    this.refreshTokenValue.set(null);
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
  }

  private storeTokens(tokens: TokenPair) {
    this.accessToken.set(tokens.accessToken);
    this.refreshTokenValue.set(tokens.refreshToken);
    localStorage.setItem('accessToken', tokens.accessToken);
    localStorage.setItem('refreshToken', tokens.refreshToken);
  }
}
