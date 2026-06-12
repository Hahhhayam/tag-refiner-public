import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { LoginFormComponent } from '../../features/auth/login-form/login-form.component';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [RouterLink, MatCardModule, LoginFormComponent],
  template: `
    <div style="max-width:400px; margin: 64px auto;">
      <mat-card>
        <mat-card-header><mat-card-title>Log in</mat-card-title></mat-card-header>
        <mat-card-content style="margin-top: 16px;">
          <app-login-form (success)="onSuccess()" />
        </mat-card-content>
        <mat-card-actions>
          <a routerLink="/register">Don't have an account? Register</a>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
})
export class LoginPageComponent {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected onSuccess() {
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? '/profile';
    this.router.navigateByUrl(returnUrl);
  }
}
