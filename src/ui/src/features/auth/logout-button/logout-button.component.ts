import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../shared/auth/auth.service';

@Component({
  selector: 'app-logout-button',
  standalone: true,
  imports: [MatButtonModule, MatIconModule],
  template: `
    <button mat-button (click)="logout()">
      <mat-icon>logout</mat-icon> Log out
    </button>
  `,
})
export class LogoutButtonComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected logout() {
    this.auth.logout().subscribe({
      complete: () => this.router.navigate(['/']),
      error: () => {
        this.auth.clearTokens();
        this.router.navigate(['/']);
      },
    });
  }
}
