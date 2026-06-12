import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { RegisterFormComponent } from '../../features/auth/register-form/register-form.component';

@Component({
  selector: 'app-register-page',
  standalone: true,
  imports: [RouterLink, MatCardModule, RegisterFormComponent],
  template: `
    <div style="max-width:400px; margin: 64px auto;">
      <mat-card>
        <mat-card-header><mat-card-title>Create account</mat-card-title></mat-card-header>
        <mat-card-content style="margin-top: 16px;">
          <app-register-form (success)="onSuccess()" />
        </mat-card-content>
        <mat-card-actions>
          <a routerLink="/login">Already have an account? Log in</a>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
})
export class RegisterPageComponent {
  private readonly router = inject(Router);
  protected onSuccess() { this.router.navigate(['/profile']); }
}
