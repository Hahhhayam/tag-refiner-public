import { ApplicationConfig, provideZoneChangeDetection } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';

import { routes } from './app.routes';
import { API_URL } from '../shared/api/api-url.token';
import { authInterceptor } from '../shared/api/auth.interceptor';
import { refreshInterceptor } from '../shared/api/refresh.interceptor';
import { errorModalInterceptor } from '../shared/api/error-modal.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes, withComponentInputBinding()),
    // errorModalInterceptor runs outermost so it only sees the *final* outcome of a
    // request — after refreshInterceptor has had its chance to silently refresh-and-retry
    // a 401. That keeps successfully-refreshed 401s from popping an error modal, while
    // every other 4XX (including a 401 whose refresh itself fails) still gets one.
    provideHttpClient(withInterceptors([errorModalInterceptor, authInterceptor, refreshInterceptor])),
    provideAnimationsAsync(),
    { provide: API_URL, useValue: 'http://localhost:5000' },
  ],
};
