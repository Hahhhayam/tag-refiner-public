import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { UserApiService } from '../../../entities/user';
import { AuthService } from '../../../shared/auth/auth.service';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-delete-account-button',
  standalone: true,
  imports: [MatButtonModule],
  template: `
    <button mat-raised-button color="warn" (click)="delete()">Delete my account</button>
  `,
})
export class DeleteAccountButtonComponent {
  private readonly api = inject(UserApiService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);

  protected delete() {
    this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete account',
        message: 'This will permanently delete your profile and tags. Your resume analysis history will be anonymised. This cannot be undone.',
        confirmLabel: 'Delete account',
      },
    }).afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.api.deleteAccount().subscribe(() => {
        this.auth.clearTokens();
        this.router.navigate(['/']);
      });
    });
  }
}
