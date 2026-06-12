import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../auth/auth.service';
import { Router } from '@angular/router';

export const refreshInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status !== 401) {
        return throwError(() => err);
      }

      // Nothing in localStorage to refresh with — posting to /auth/refresh would just
      // be a guaranteed-to-fail round trip. Skip it and go straight to login.
      if (!auth.hasRefreshToken()) {
        auth.clearTokens();
        router.navigate(['/login']);
        return throwError(() => err);
      }

      return auth.refresh().pipe(
        switchMap(() => next(req.clone({
          setHeaders: { Authorization: `Bearer ${auth.accessToken()}` },
        }))),
        catchError(refreshErr => {
          auth.clearTokens();
          router.navigate(['/login']);
          return throwError(() => refreshErr);
        }),
      );
    }),
  );
};
