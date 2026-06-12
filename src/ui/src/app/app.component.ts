import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatToolbarModule } from '@angular/material/toolbar';
import { AuthService } from '../shared/auth/auth.service';
import { LogoutButtonComponent } from '../features/auth/logout-button/logout-button.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, MatToolbarModule, MatButtonModule, LogoutButtonComponent],
  template: `
    <mat-toolbar color="primary">
      <a routerLink="/" style="color:inherit; text-decoration:none; font-weight:600;">TagRefiner</a>
      <span style="flex:1"></span>
      <a mat-button routerLink="/search">Search</a>
      @if (auth.isLoggedIn()) {
        <a mat-button routerLink="/profile">My profile</a>
        <app-logout-button />
      } @else {
        <a mat-button routerLink="/login">Log in</a>
        <a mat-button routerLink="/register">Register</a>
      }
    </mat-toolbar>

    <router-outlet />
  `,
  styleUrl: './app.component.scss',
})
export class AppComponent {
  protected readonly auth = inject(AuthService);
}
