import { Component, inject, output } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { AuthService } from '../../../shared/auth/auth.service';

function passwordsMatch(group: AbstractControl): ValidationErrors | null {
  const pw = group.get('password')?.value;
  const confirm = group.get('confirmPassword')?.value;
  return pw === confirm ? null : { passwordMismatch: true };
}

@Component({
  selector: 'app-register-form',
  standalone: true,
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  template: `
    <form [formGroup]="form" (ngSubmit)="submit()" class="flex-col gap-16">
      <mat-form-field>
        <mat-label>Email</mat-label>
        <input matInput type="email" formControlName="email" />
        @if (form.controls.email.hasError('required')) {
          <mat-error>Email is required</mat-error>
        }
        @if (form.controls.email.hasError('email')) {
          <mat-error>Enter a valid email</mat-error>
        }
      </mat-form-field>

      <mat-form-field>
        <mat-label>Display name</mat-label>
        <input matInput formControlName="displayName" />
        @if (form.controls.displayName.hasError('required')) {
          <mat-error>Display name is required</mat-error>
        }
      </mat-form-field>

      <mat-form-field>
        <mat-label>Password</mat-label>
        <input matInput type="password" formControlName="password" />
        @if (form.controls.password.hasError('required')) {
          <mat-error>Password is required</mat-error>
        }
      </mat-form-field>

      <mat-form-field>
        <mat-label>Confirm password</mat-label>
        <input matInput type="password" formControlName="confirmPassword" />
        @if (form.hasError('passwordMismatch') && form.controls.confirmPassword.touched) {
          <mat-error>Passwords do not match</mat-error>
        }
      </mat-form-field>

      @if (errorMessage) {
        <mat-error>{{ errorMessage }}</mat-error>
      }

      <button mat-raised-button color="primary" type="submit" [disabled]="form.invalid || loading">
        Register
      </button>
    </form>
  `,
})
export class RegisterFormComponent {
  readonly success = output<void>();

  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);

  protected loading = false;
  protected errorMessage = '';

  protected readonly form = this.fb.group(
    {
      email: ['', [Validators.required, Validators.email]],
      displayName: ['', [Validators.required, Validators.maxLength(256)]],
      password: ['', Validators.required],
      confirmPassword: ['', Validators.required],
    },
    { validators: passwordsMatch },
  );

  protected submit() {
    if (this.form.invalid) return;
    this.loading = true;
    this.errorMessage = '';

    const { email, displayName, password } = this.form.getRawValue();
    this.auth.register(email!, displayName!, password!).subscribe({
      next: () => {
        this.loading = false;
        this.success.emit();
      },
      error: () => {
        this.loading = false;
        this.errorMessage = 'Registration failed. Email may already be in use.';
      },
    });
  }
}
