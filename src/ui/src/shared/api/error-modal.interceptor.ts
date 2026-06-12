import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { catchError, throwError } from 'rxjs';
import { ErrorDialogComponent, ErrorDialogData } from '../ui/error-dialog/error-dialog.component';

const FALLBACK_MESSAGE = 'Something went wrong. Please try again.';

/**
 * Global 4XX handler: shows the BE-provided message (ExceptionMiddleware's `title`)
 * in a modal dialog, no matter which feature triggered the request.
 *
 * Registered OUTERMOST (first) in the interceptor chain — see app.config.ts — so it
 * only observes the *final* outcome of a request: a 401 that refreshInterceptor
 * silently refreshes-and-retries never reaches here as an error, while one whose
 * refresh fails (or any other 4XX) does, and gets a modal like everything else.
 */
export const errorModalInterceptor: HttpInterceptorFn = (req, next) => {
  const dialog = inject(MatDialog);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status >= 400 && err.status < 500) {
        showErrorModal(dialog, err);
      }

      return throwError(() => err);
    }),
  );
};

function showErrorModal(dialog: MatDialog, err: HttpErrorResponse): void {
  // Avoid stacking duplicate modals when several requests fail at once (e.g. a page
  // firing parallel calls that all 404/401 together).
  const alreadyOpen = dialog.openDialogs.some(ref => ref.componentInstance instanceof ErrorDialogComponent);
  if (alreadyOpen) {
    return;
  }

  const message = typeof err.error?.title === 'string' ? err.error.title : FALLBACK_MESSAGE;

  dialog.open<ErrorDialogComponent, ErrorDialogData>(ErrorDialogComponent, {
    data: { message },
  });
}
